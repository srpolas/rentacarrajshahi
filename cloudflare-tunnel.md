# 🛡️ Cloudflare Tunnel Setup Guide for Rent A Car Rajshahi

Using a Cloudflare Tunnel (`cloudflared`) secures your server by routing traffic from Cloudflare's edge directly to your local loopback interfaces (`localhost`) without opening public ports (like 80 or 443) on your firewall.

---

## 1. Install `cloudflared` on the Server

Run the appropriate command for your Linux OS distribution:

### For Debian/Ubuntu (APT)
```bash
# Add Cloudflare's gpg key
sudo mkdir -p --mode=0755 /usr/share/keyrings
curl -fsSL https://pkg.cloudflare.com/cloudflare-main.gpg | sudo tee /usr/share/keyrings/cloudflare-main.gpg >/dev/null

# Add repository to APT sources
echo 'deb [signed-by=/usr/share/keyrings/cloudflare-main.gpg] https://pkg.cloudflare.com/cloudflared/ bullseye main' | sudo tee /etc/apt/sources.list.d/cloudflared.list

# Install cloudflared
sudo apt-get update && sudo apt-get install cloudflared
```

---

## 2. Authenticate and Create the Tunnel

### Step A: Authenticate cloudflared
Run the following command on the server terminal. It will output a URL; open it in your browser and log in with your Cloudflare account, then select `rentacarrajshahi.com`:
```bash
cloudflared tunnel login
```
This saves the authentication certificate file at `~/.cloudflare-access/cert.pem` or `~/.cloudflared/cert.pem`.

### Step B: Create the Tunnel
Create the tunnel by specifying a name (e.g., `rentacar-tunnel`):
```bash
cloudflared tunnel create rentacar-tunnel
```
**Output example:**
```text
Created tunnel rentacar-tunnel with id 12345678-abcd-1234-abcd-1234567890ab
```
*Take note of the UUID generated.*

---

## 3. Configure the Tunnel

1. Copy the template configuration file we created in the workspace:
   `cp /home/srpolas/Projects/RentACarRajshahi/tunnel-config.yml ~/.cloudflared/config.yml`
2. Edit `~/.cloudflared/config.yml` and replace:
   - `YOUR_TUNNEL_UUID` with the UUID generated in **Step B**.
   - Ensure the `credentials-file` path points to the credentials JSON file created automatically under `~/.cloudflared/<UUID>.json`.

---

## 4. Route DNS Traffic to the Tunnel

Create the DNS CNAME records at Cloudflare pointing to your tunnel daemon:
```bash
cloudflared tunnel route dns rentacar-tunnel rentacarrajshahi.com
cloudflared tunnel route dns rentacar-tunnel www.rentacarrajshahi.com
```

---

## 5. Directly proxying Kestrel on Port 90
Since another application is using port 80, this setup routes traffic from the Cloudflare Tunnel directly to Kestrel on port 90, completely bypassing the need for Nginx.

We have configured Kestrel in your [appsettings.json](file:///home/srpolas/Projects/RentACarRajshahi/src/RentACarRajshahi.WebApi/appsettings.json) to bind to port 90:
```json
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://*:90"
      }
    }
  }
```

---

## 6. Run the Tunnel as a System Service

To run the tunnel automatically at system startup:
```bash
# Install the systemd service (copies config to /etc/cloudflared/config.yml)
sudo cloudflared --config ~/.cloudflared/config.yml service install

# Enable and start the system service
sudo systemctl enable cloudflared
sudo systemctl start cloudflared

# Verify service is running
sudo systemctl status cloudflared
```
The application is now securely exposed to the web on `https://rentacarrajshahi.com`!
