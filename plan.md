Here is a comprehensive web design blueprint and full feature specification for your brand new Rent A Car Rajshahi application, optimized for a powerful enterprise stack using .NET Core 8, SQL Server 2022, and Nginx.

🎨 Modern & Catchy Design Concept
To transition from your current website to a high-converting, premium platform, the design focuses on minimalist luxury, speed, and mobile-first responsiveness:

Color Palette: Midnight Obsidian Black (#0B0C10) for a premium layout foundation, paired with Neon Emerald Green (#00E676) for hyper-noticeable Action buttons (CTAs) and Platinum Silver (#EAEAEA) for clean text.

Typography: Bold, clean sans-serif fonts (Syne for aggressive, premium headings; Inter for readable body text).Hero Section: A minimalist, high-impact background featuring your flagship vehicles (like the Premio or Noah) with an embedded floating Instant Booking Widget inspired by modern travel platforms.

Visual Enhancements: Smooth micro-interactions, skeleton loading screens for instantaneous feedback, and custom high-resolution cards showing clean vehicle badges, seating capacity, and real-time available tag markers.


🚀 Complete Product Feature List
1. Customer-Facing Portal (Frontend)

Smart Rental Widget: Tabbed interactive search for Round Trip, One Way, or Chauffeur Driven rentals.
Live Fleet Catalog: Grid view with advanced filtration system (Filter by Class: Sedan/SUV/Microbus, Model: Premio/Axio/Noah, Pricing, and Fuel Type).
Interactive Booking Calendar: Visual reservation timeline preventing overlap, powered by server-side temporal validation.
Localized Add-ons: One-click toggles for add-ons during checkout (e.g., Driver Accommodations, Fuel Pre-payment, Event/Wedding Decoration packages).
Digital Wallet & Checkout: Multi-currency processing integrated natively with secure local payment gateways (bKash, Nagad, Visa/Mastercard via SSLCommerz).
Customer Profile Dashboard: Secure login for repeat corporate/B2B or individual clients to download invoices, track ongoing trips, and request modifications.


2. Fleet & Operations Engine (Backoffice Admin)

Real-Time Fleet Grid: Live color-coded vehicle matrix showing current status: Available, Out on Trip, In Maintenance, or Reserved.
Dynamic Pricing Matrix: Admin controls to set base rates, mileage allowances, and custom rules for high-demand wedding/festive seasons.
Maintenance & Odometer Log: Tracks routine maintenance schedules (Engine Oil changes, tire rotations) synced with digital vehicle health cards.
Chauffeur Allocation System: Manage available company drivers, assign them to specific bookings, and track their shift logs/duty hours.

3. Enterprise Infrastructure (.NET Core 8 & SQL 2022)

Stored Procedure Isolation: High-performance database layer leveraging SQL Server 2022 Temporal Tables to preserve historic trip audit tracks safely.
Distributed Caching: Output caching on Nginx paired with .NET Core Memory Cache for lightning-fast loads of static page components.
Automated SMS Reminders: Native notification queues (Twilio/Infobip integration) sending instant booking pins and pickup updates.