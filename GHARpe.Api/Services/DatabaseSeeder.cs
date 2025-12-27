using Microsoft.EntityFrameworkCore;
using GHARpe.Api.Data;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Services;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(JobDbContext context)
    {
        // Seed users first
        await SeedUsersAsync(context);
        
        // Seed categories if none exist
        await SeedCategoriesAsync(context);
        
        // Seed sample jobs if none exist
        await SeedJobsAsync(context);
        
        // Seed quotes and leads
        await SeedQuotesAndLeadsAsync(context);
    }

    private static async Task SeedUsersAsync(JobDbContext context)
    {
        var authService = new AuthService(context, null!);
        
        // Check if admin user exists
        var adminExists = await context.Users.AnyAsync(u => u.Email == "admin@gharpe.com");
        
        if (!adminExists)
        {
            var adminUser = new User
            {
                Email = "admin@gharpe.com",
                FullName = "System Administrator",
                PasswordHash = authService.HashPassword("admin123"),
                Role = UserRoles.Admin,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                AvatarUrl = "https://ui-avatars.com/api/?name=System+Administrator&background=0d6efd&color=fff"
            };
            
            context.Users.Add(adminUser);
        }
        
        // Create sample users if they don't exist
        var sampleUsers = new List<(string email, string fullName, string role)>
        {
            ("user@gharpe.com", "Test User", UserRoles.User),
            ("john.smith@example.com", "John Smith", UserRoles.User),
            ("sarah.johnson@example.com", "Sarah Johnson", UserRoles.User),
            ("mike.wilson@example.com", "Mike Wilson", UserRoles.User),
            ("emma.brown@example.com", "Emma Brown", UserRoles.User),
            ("david.davis@example.com", "David Davis", UserRoles.User),
            ("lisa.garcia@example.com", "Lisa Garcia", UserRoles.User),
            ("james.miller@example.com", "James Miller", UserRoles.User),
            ("anna.martinez@example.com", "Anna Martinez", UserRoles.User),
            ("robert.taylor@example.com", "Robert Taylor", UserRoles.User),
            ("jennifer.anderson@example.com", "Jennifer Anderson", UserRoles.User)
        };
        
        foreach (var (email, fullName, role) in sampleUsers)
        {
            var userExists = await context.Users.AnyAsync(u => u.Email == email);
            if (!userExists)
            {
                var user = new User
                {
                    Email = email,
                    FullName = fullName,
                    PasswordHash = authService.HashPassword("password123"),
                    Role = role,
                    CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 30)),
                    IsActive = true,
                    AvatarUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(fullName)}&background=random&color=fff"
                };
                
                context.Users.Add(user);
            }
        }
        
        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(JobDbContext context)
    {
        var categoriesExist = await context.Categories.AnyAsync();
        if (!categoriesExist)
        {
            var categories = new List<Category>
            {
                new Category { Name = "Construction", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Plumbing", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Electrical", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "HVAC", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Landscaping", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Cleaning", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Painting", IsActive = true, CreatedDate = DateTime.UtcNow },
                new Category { Name = "Roofing", IsActive = true, CreatedDate = DateTime.UtcNow }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedJobsAsync(JobDbContext context)
    {
        var jobsExist = await context.Jobs.AnyAsync();
        if (!jobsExist)
        {
            var users = await context.Users.Where(u => u.Role == UserRoles.User).ToListAsync();
            var categories = await context.Categories.ToListAsync();
            
            var jobStatuses = new[] { "Pending Approval", "Accepting Quotes", "In Progress", "Completed", "Cancelled" };
            var cities = new[] { "Sydney", "Melbourne", "Brisbane", "Perth", "Adelaide", "Gold Coast", "Newcastle", "Canberra" };
            
            var sampleJobs = new List<Job>
            {
                new Job
                {
                    Title = "Complete Kitchen Renovation",
                    Description = "Full kitchen renovation including new cabinets, granite countertops, stainless steel appliances, and modern lighting. Looking for experienced contractors with portfolio of similar work.",
                    PostedDate = DateTime.UtcNow.AddDays(-15),
                    Status = jobStatuses[1], // Accepting Quotes

                    City = cities[0],
                    Address = "123 Harbour Bridge Rd, Sydney NSW 2000",
                    PhoneNumber = "+61 2 9876 5432",
                    Notes = "Prefer contractors with 5+ years experience. Budget is flexible for quality work.",
                    Measurements = "Kitchen: 4m x 3.5m, Island: 2m x 1m",
                    Deadline = DateTime.UtcNow.AddDays(45),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Emergency Plumbing Repair",
                    Description = "Urgent: Burst pipe in master bathroom causing water damage. Need immediate professional plumber to fix and assess damage.",
                    PostedDate = DateTime.UtcNow.AddDays(-2),
                    Status = jobStatuses[2], // In Progress
                    City = cities[1],
                    Address = "456 Collins St, Melbourne VIC 3000",
                    PhoneNumber = "+61 3 8765 4321",
                    Notes = "Available 24/7 for emergency repair. Insurance claim may be involved.",
                    Measurements = "Bathroom: 3m x 2.5m, affected area: 2m x 1.5m",
                    Deadline = DateTime.UtcNow.AddDays(1),
                    CategoryId = categories.First(c => c.Name == "Plumbing").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "House Electrical Rewiring",
                    Description = "Complete electrical rewiring for 3-bedroom house built in 1970s. Need to bring up to current safety standards and add modern outlets.",
                    PostedDate = DateTime.UtcNow.AddDays(-8),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[2],
                    Address = "789 Queen St, Brisbane QLD 4000",
                    PhoneNumber = "+61 7 7654 3210",
                    Notes = "Licensed electrician required. Will need electrical safety certificate upon completion.",
                    Measurements = "House: 150sqm, 3 bedrooms, 2 bathrooms, kitchen, living areas",
                    Deadline = DateTime.UtcNow.AddDays(30),
                    CategoryId = categories.First(c => c.Name == "Electrical").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "HVAC System Installation",
                    Description = "Install new ducted air conditioning system for 4-bedroom home. Remove old system and install energy-efficient replacement.",
                    PostedDate = DateTime.UtcNow.AddDays(-12),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[3],
                    Address = "321 Swan River Dr, Perth WA 6000",
                    PhoneNumber = "+61 8 6543 2109",
                    Notes = "Prefer Daikin or Mitsubishi systems. Energy efficiency is important.",
                    Measurements = "House: 200sqm, 4 bedrooms, open plan living",
                    Deadline = DateTime.UtcNow.AddDays(21),
                    CategoryId = categories.First(c => c.Name == "HVAC").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Garden Landscaping Project",
                    Description = "Transform backyard into modern landscape with native plants, water feature, and entertainment area. Include irrigation system.",
                    PostedDate = DateTime.UtcNow.AddDays(-6),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[4],
                    Address = "654 North Terrace, Adelaide SA 5000",
                    PhoneNumber = "+61 8 5432 1098",
                    Notes = "Sustainable design preferred. Must work around existing large gum tree.",
                    Measurements = "Backyard: 15m x 12m, existing deck: 4m x 3m",
                    Deadline = DateTime.UtcNow.AddDays(60),
                    CategoryId = categories.First(c => c.Name == "Landscaping").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Office Deep Cleaning",
                    Description = "Post-renovation deep cleaning for commercial office space. Include carpet cleaning, window cleaning, and sanitization.",
                    PostedDate = DateTime.UtcNow.AddDays(-4),
                    Status = jobStatuses[3], // Completed
                    City = cities[5],
                    Address = "987 Surfers Paradise Blvd, Gold Coast QLD 4217",
                    PhoneNumber = "+61 7 4321 0987",
                    Notes = "Must be completed over weekend. Eco-friendly products preferred.",
                    Measurements = "Office: 300sqm, 15 rooms, 2 bathrooms, kitchen",
                    Deadline = DateTime.UtcNow.AddDays(-1),
                    CategoryId = categories.First(c => c.Name == "Cleaning").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Exterior House Painting",
                    Description = "Paint exterior of 2-story house including preparation, primer, and 2 coats of quality exterior paint. Include trim and gutters.",
                    PostedDate = DateTime.UtcNow.AddDays(-10),
                    Status = jobStatuses[2], // In Progress
                    City = cities[6],
                    Address = "147 Hunter St, Newcastle NSW 2300",
                    PhoneNumber = "+61 2 3210 9876",
                    Notes = "Weather-dependent work. Dulux paint preferred. Color consultation included.",
                    Measurements = "House: 2-story, approx 180sqm wall area, 50m trim",
                    Deadline = DateTime.UtcNow.AddDays(14),
                    CategoryId = categories.First(c => c.Name == "Painting").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Roof Repair and Maintenance",
                    Description = "Fix damaged tiles, clean gutters, and general roof maintenance. Some tiles need replacement after recent storm damage.",
                    PostedDate = DateTime.UtcNow.AddDays(-7),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[7],
                    Address = "258 Commonwealth Ave, Canberra ACT 2600",
                    PhoneNumber = "+61 2 2109 8765",
                    Notes = "Insurance work. Need detailed quote for insurance claim. Safety is priority.",
                    Measurements = "Roof: 120sqm, terracotta tiles, 2 valleys, 40m guttering",
                    Deadline = DateTime.UtcNow.AddDays(10),
                    CategoryId = categories.First(c => c.Name == "Roofing").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                }
            };
            
            // Add more realistic jobs to reach 20+
            var additionalJobs = new List<Job>
            {
                new Job
                {
                    Title = "Bathroom Renovation - Modern Design",
                    Description = "Complete bathroom renovation including new tiles, vanity, shower screen, and fixtures. Looking for modern, minimalist design with quality finishes.",
                    PostedDate = DateTime.UtcNow.AddDays(-5),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[0],
                    Address = "42 Circular Quay, Sydney NSW 2000",
                    PhoneNumber = "+61 2 9555 1234",
                    Notes = "Budget: $15,000-$20,000. Prefer waterproof membrane and heated floors.",
                    Measurements = "Bathroom: 2.5m x 2m, shower: 1.2m x 0.9m",
                    Deadline = DateTime.UtcNow.AddDays(35),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Solar Panel Installation",
                    Description = "Install 6.6kW solar panel system on residential roof. Include inverter, monitoring system, and grid connection.",
                    PostedDate = DateTime.UtcNow.AddDays(-3),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[1],
                    Address = "88 Flinders Lane, Melbourne VIC 3000",
                    PhoneNumber = "+61 3 9444 5678",
                    Notes = "North-facing roof, minimal shading. CEC approved installer required.",
                    Measurements = "Roof area: 40sqm, tilt: 25 degrees, north-facing",
                    Deadline = DateTime.UtcNow.AddDays(28),
                    CategoryId = categories.First(c => c.Name == "Electrical").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Pool Maintenance & Repair",
                    Description = "Weekly pool cleaning service and repair of pool pump. Also need to fix cracked tiles around pool edge.",
                    PostedDate = DateTime.UtcNow.AddDays(-9),
                    Status = jobStatuses[2], // In Progress
                    City = cities[2],
                    Address = "156 Story Bridge Ave, Brisbane QLD 4000",
                    PhoneNumber = "+61 7 3333 9012",
                    Notes = "Pool size: 8m x 4m. Pump is 5 years old, may need replacement.",
                    Measurements = "Pool: 8m x 4m x 1.8m deep, surrounding area: 12m x 8m",
                    Deadline = DateTime.UtcNow.AddDays(7),
                    CategoryId = categories.First(c => c.Name == "Cleaning").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Deck Construction - Timber",
                    Description = "Build new timber deck with stairs and railing. Use treated pine or hardwood. Include building permit application.",
                    PostedDate = DateTime.UtcNow.AddDays(-11),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[3],
                    Address = "73 Kings Park Rd, Perth WA 6000",
                    PhoneNumber = "+61 8 6222 3456",
                    Notes = "Elevated deck 1.2m high. Must comply with building codes.",
                    Measurements = "Deck: 6m x 4m, height: 1.2m, stairs: 1.2m wide",
                    Deadline = DateTime.UtcNow.AddDays(42),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Driveway Resurfacing",
                    Description = "Remove old concrete driveway and install new exposed aggregate finish. Include proper drainage and edging.",
                    PostedDate = DateTime.UtcNow.AddDays(-6),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[4],
                    Address = "91 Rundle Mall, Adelaide SA 5000",
                    PhoneNumber = "+61 8 8111 7890",
                    Notes = "Driveway has cracks and uneven surface. Prefer light grey aggregate.",
                    Measurements = "Driveway: 15m x 3m, slight slope towards street",
                    Deadline = DateTime.UtcNow.AddDays(21),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Hot Water System Replacement",
                    Description = "Replace old electric hot water system with new gas instantaneous unit. Include gas line connection and removal of old unit.",
                    PostedDate = DateTime.UtcNow.AddDays(-1),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[5],
                    Address = "234 Broadbeach Blvd, Gold Coast QLD 4218",
                    PhoneNumber = "+61 7 5555 2468",
                    Notes = "Current system is 15 years old and failing. Gas line already available.",
                    Measurements = "Current unit: 315L electric, location: outdoor",
                    Deadline = DateTime.UtcNow.AddDays(14),
                    CategoryId = categories.First(c => c.Name == "Plumbing").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Fence Installation - Colorbond",
                    Description = "Install new Colorbond fence along rear boundary. Remove old timber fence and install new posts and panels.",
                    PostedDate = DateTime.UtcNow.AddDays(-13),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[6],
                    Address = "67 Honeysuckle Dr, Newcastle NSW 2300",
                    PhoneNumber = "+61 2 4999 1357",
                    Notes = "Fence length: 25m. Prefer Monument colour. Include gate.",
                    Measurements = "Fence line: 25m, height: 1.8m, gate: 1m wide",
                    Deadline = DateTime.UtcNow.AddDays(28),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Air Conditioning Service",
                    Description = "Annual service and maintenance of ducted air conditioning system. Clean filters, check refrigerant levels, and test all zones.",
                    PostedDate = DateTime.UtcNow.AddDays(-4),
                    Status = jobStatuses[3], // Completed
                    City = cities[7],
                    Address = "45 Parliament House Dr, Canberra ACT 2600",
                    PhoneNumber = "+61 2 6111 8642",
                    Notes = "System is 3 years old Daikin. Last serviced 12 months ago.",
                    Measurements = "House: 180sqm, 6 zones, ducted system",
                    Deadline = DateTime.UtcNow.AddDays(-2),
                    CategoryId = categories.First(c => c.Name == "HVAC").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Interior Painting - 3 Bedrooms",
                    Description = "Paint 3 bedrooms and hallway. Include ceiling and walls. Preparation work required for some wall imperfections.",
                    PostedDate = DateTime.UtcNow.AddDays(-8),
                    Status = jobStatuses[2], // In Progress
                    City = cities[0],
                    Address = "123 Opera House Way, Sydney NSW 2000",
                    PhoneNumber = "+61 2 9777 4321",
                    Notes = "Neutral colours preferred. Some minor wall repairs needed.",
                    Measurements = "Bedroom 1: 4m x 3m, Bedroom 2: 3.5m x 3m, Bedroom 3: 3m x 3m, Hallway: 8m x 1.2m",
                    Deadline = DateTime.UtcNow.AddDays(12),
                    CategoryId = categories.First(c => c.Name == "Painting").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Gutter Cleaning & Repair",
                    Description = "Clean all gutters and downpipes. Repair loose brackets and replace damaged sections. Include roof inspection.",
                    PostedDate = DateTime.UtcNow.AddDays(-2),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[1],
                    Address = "89 Yarra River Rd, Melbourne VIC 3000",
                    PhoneNumber = "+61 3 8888 9753",
                    Notes = "2-story house, some gutters are blocked. Safety equipment required.",
                    Measurements = "House perimeter: 60m guttering, 4 downpipes",
                    Deadline = DateTime.UtcNow.AddDays(10),
                    CategoryId = categories.First(c => c.Name == "Roofing").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Garden Irrigation System",
                    Description = "Install automatic sprinkler system for front and back gardens. Include timer, zones for different plant types, and drip irrigation for garden beds.",
                    PostedDate = DateTime.UtcNow.AddDays(-14),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[2],
                    Address = "77 Botanic Gardens St, Brisbane QLD 4000",
                    PhoneNumber = "+61 7 3222 6789",
                    Notes = "Water-efficient system preferred. Include rain sensor.",
                    Measurements = "Front garden: 8m x 6m, Back garden: 12m x 10m, Garden beds: 15m total length",
                    Deadline = DateTime.UtcNow.AddDays(35),
                    CategoryId = categories.First(c => c.Name == "Landscaping").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                },
                new Job
                {
                    Title = "Tile Repair - Kitchen Splashback",
                    Description = "Replace cracked tiles in kitchen splashback and re-grout entire area. Match existing tile pattern and colour.",
                    PostedDate = DateTime.UtcNow.AddDays(-7),
                    Status = jobStatuses[1], // Accepting Quotes
                    City = cities[3],
                    Address = "55 Swan Valley Rd, Perth WA 6000",
                    PhoneNumber = "+61 8 6333 1122",
                    Notes = "Subway tiles, white with grey grout. 6 tiles need replacement.",
                    Measurements = "Splashback area: 3m x 0.6m, tiles: 75mm x 150mm",
                    Deadline = DateTime.UtcNow.AddDays(14),
                    CategoryId = categories.First(c => c.Name == "Construction").CategoryId,
                    PosterId = users[Random.Shared.Next(users.Count)].Id
                }
            };
            
            // Add 30 more diverse sample jobs
            var moreJobs = new List<Job>();
            var jobTitles = new[]
            {
                "Kitchen Cabinet Installation", "Bathroom Tile Replacement", "Garage Door Repair", "Window Cleaning Service",
                "Carpet Steam Cleaning", "Outdoor Deck Staining", "Ceiling Fan Installation", "Driveway Pressure Washing",
                "Garden Hedge Trimming", "Interior Wall Painting", "Toilet Replacement", "Light Fixture Installation",
                "Gutter Guard Installation", "Pool Filter Cleaning", "Fence Gate Repair", "Concrete Path Installation",
                "Shower Screen Replacement", "Kitchen Splashback Tiling", "Outdoor Lighting Setup", "Lawn Mowing Service",
                "Wardrobe Assembly", "Balcony Waterproofing", "Exhaust Fan Installation", "Garden Bed Preparation",
                "Door Lock Replacement", "Patio Cleaning", "Smoke Alarm Installation", "Tree Pruning Service",
                "Blind Installation", "Grout Cleaning and Sealing"
            };
            
            var descriptions = new[]
            {
                "Professional service with quality materials and workmanship guarantee.",
                "Experienced tradesperson required for residential property maintenance.",
                "Quick and efficient service needed. Flexible timing available.",
                "Looking for reliable contractor with good references and insurance.",
                "Quality work required with attention to detail and clean finish.",
                "Urgent repair needed. Available for immediate start if possible.",
                "Seeking experienced professional for home improvement project.",
                "Regular maintenance service required. Long-term relationship preferred."
            };
            
            var imageUrls = new[]
            {
                "https://images.unsplash.com/photo-1581578731548-c64695cc6952?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1504307651254-35680f356dfd?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1581578017426-462ea8e0e3c1?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1558618047-3c8c76ca7d13?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1562259949-e8e7689d7828?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1581578731548-c64695cc6952?w=400&h=300&fit=crop",
                "https://images.unsplash.com/photo-1558618047-3c8c76ca7d13?w=400&h=300&fit=crop"
            };
            
            for (int i = 0; i < 30; i++)
            {
                var randomCategory = categories[Random.Shared.Next(categories.Count)];
                var randomUser = users[Random.Shared.Next(users.Count)];
                var randomCity = cities[Random.Shared.Next(cities.Length)];
                var randomStatus = jobStatuses[Random.Shared.Next(jobStatuses.Length)];
                var hasImage = Random.Shared.Next(0, 100) < 70; // 70% chance of having an image
                
                moreJobs.Add(new Job
                {
                    Title = jobTitles[i % jobTitles.Length],
                    Description = descriptions[Random.Shared.Next(descriptions.Length)],
                    PostedDate = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 30)),
                    Status = randomStatus,
                    City = randomCity,
                    Address = $"{Random.Shared.Next(1, 999)} {GetRandomStreetName()} {(Random.Shared.Next(0, 2) == 0 ? "St" : "Ave")}, {randomCity}",
                    PhoneNumber = $"+61 {Random.Shared.Next(2, 9)} {Random.Shared.Next(1000, 9999)} {Random.Shared.Next(1000, 9999)}",
                    Notes = Random.Shared.Next(0, 100) < 60 ? "Please contact for more details and site inspection." : null,
                    Measurements = Random.Shared.Next(0, 100) < 40 ? $"Area: {Random.Shared.Next(10, 200)}sqm" : null,
                    Deadline = Random.Shared.Next(0, 100) < 50 ? DateTime.UtcNow.AddDays(Random.Shared.Next(7, 60)) : null,
                    ImageUrl = hasImage ? imageUrls[Random.Shared.Next(imageUrls.Length)] : null,
                    CategoryId = randomCategory.CategoryId,
                    PosterId = randomUser.Id
                });
            }
            
            sampleJobs.AddRange(additionalJobs);
            sampleJobs.AddRange(moreJobs);

            context.Jobs.AddRange(sampleJobs);
            await context.SaveChangesAsync();
        }
    }
    
    private static string GetRandomStreetName()
    {
        var streetNames = new[] { "Main", "High", "Church", "King", "Queen", "George", "Park", "Victoria", "Albert", "Elizabeth", "William", "James", "Charles", "Mary", "John", "Smith" };
        return streetNames[Random.Shared.Next(streetNames.Length)];
    }
    
    private static async Task SeedQuotesAndLeadsAsync(JobDbContext context)
    {
        var quotesExist = await context.Quotes.AnyAsync();
        var leadsExist = await context.Leads.AnyAsync();
        
        if (!quotesExist || !leadsExist)
        {
            var jobs = await context.Jobs.ToListAsync();
            var contractors = await context.Users.Where(u => u.Role == UserRoles.User).ToListAsync();
            var customers = await context.Users.Where(u => u.Role == UserRoles.User).ToListAsync();
            
            var quoteStatuses = new[] { QuoteStatus.Pending, QuoteStatus.Accepted, QuoteStatus.Rejected, QuoteStatus.Withdrawn };
            
            // Create quotes for some jobs
            if (!quotesExist && contractors.Any())
            {
                var quotes = new List<Quote>();
                
                foreach (var job in jobs.Take(35)) // Add quotes to first 35 jobs
                {
                    var numQuotes = Random.Shared.Next(0, 5); // 0-4 quotes per job (some jobs have no quotes)
                    if (numQuotes > 0)
                    {
                        var selectedContractors = contractors.OrderBy(x => Random.Shared.Next()).Take(numQuotes);
                        
                        foreach (var contractor in selectedContractors)
                        {
                            quotes.Add(new Quote
                            {
                                JobId = job.JobId,
                                SubmittedByUserId = contractor.Id,
                                Amount = Random.Shared.Next(500, 15000),
                                Status = quoteStatuses[Random.Shared.Next(quoteStatuses.Length)],
                                DateSubmitted = job.PostedDate.AddDays(Random.Shared.Next(1, 5)),
                                Notes = $"Professional {job.Title.ToLower()} service. Includes materials and labor. Free consultation available.",
                                CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 10))
                            });
                        }
                    }
                }
                
                context.Quotes.AddRange(quotes);
            }
            
            // Create leads (favorites) for some jobs
            if (!leadsExist && customers.Any())
            {
                var leads = new List<Lead>();
                
                foreach (var job in jobs.Take(12)) // Add leads to first 12 jobs
                {
                    var numLeads = Random.Shared.Next(1, 3); // 1-2 leads per job
                    var selectedCustomers = customers.OrderBy(x => Random.Shared.Next()).Take(numLeads);
                    
                    foreach (var customer in selectedCustomers)
                    {
                        // Don't create lead if customer is the job poster
                        if (customer.Id != job.PosterId)
                        {
                            leads.Add(new Lead
                            {
                                JobId = job.JobId,
                                UserId = customer.Id,
                                Email = customer.Email,
                                FullName = customer.FullName,
                                FavoritedAt = job.PostedDate.AddDays(Random.Shared.Next(0, 3)),
                                IsActive = true,
                                CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 8))
                            });
                        }
                    }
                }
                
                context.Leads.AddRange(leads);
            }
            
            await context.SaveChangesAsync();
        }
    }
}