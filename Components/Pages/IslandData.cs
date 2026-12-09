
namespace DiscoverTheBahamas1.Components.Pages;
public class IslandData
{
    public static List<Island> Islands = new()
    {
        new Island
        {
            Name = "Cat Island",
            Slug = "catisland",
            Image = "/images/cat-island.jpg",
            Description = "A peaceful, laid-back Out Island where traditional Bahamian culture is still deeply lived.",
            Region = "Central Bahamas",
            Capital = "Arthur's Town",
            Attractions = [],
            Text = "<strong>The Hermitage on Mount Alvernia</strong>"+"<br />" +
                   "Set atop the highest point in The Bahamas at 206 feet (locally known as Como Hill), " +
                   "this miniature medieval-style stone monastery was built by hand in 1939 by Father Jerome Hawes." +
                   "A short hike past rock-carved Stations of the Cross leads to panoramic views of both coasts.<br />"+"<br />"+
                   "<strong>Greenwood Beach</strong>"+"<br />" +
                   "An uncrowded eight-mile stretch of pale pink sand on the island's southeastern Atlantic coast, " +
                   "ideal for quiet walks, beachcombing, and ocean views.<br />"+"<br />"+
                   "<strong>Deveaux Mansion Ruins</strong>"+"<br />" +
                   "The crumbling, vine-draped remains of an 18th-century cotton plantation manor once owned by Colonel Andrew Deveaux," +
                   "offering a glimpse into the island's Loyalist era."
                   
                   
        },
        new Island()
        {
            Name = "Rum Cay",
            Slug = "rumcay",
            Image = "/images/rum-cay.jpg",
            Description = "A Rich Man's Dream, a Poor Man's Paradise.",
            Region = "Central Bahamas",
            Capital = "Port Nelson",
            Attractions = [],
            Text ="<strong>HMS Conqueror Shipwreck (Off Sumner Point Reef)</strong>" +"<br />"+
                   "The submerged remains of Britain's first propeller-driven, 101-gun warship, which sank in 1861. " +
                   "Resting in about 30 feet of clear water, the site serves as an official underwater museum teeming with coral and marine life."+
                   " Best For: Scuba diving and snorkeling.<br />"+"<br />"+
                   "<strong>Hartford Cave(Northern Rum Cay)</strong>" +"<br />"+
                   " A coastal limestone cavern famous for preserving one of the largest displays of Lucayan-Arawak petroglyphs and carvings in The Bahamas." +
                   "Best For: History buffs and guided island exploration.<br />"+"<br />"+
                   "<strong>Port Nelson</strong>"+"<br />"+
                   "Rum Cay's sole inhabited settlement, set amid coconut groves with a quiet, off-the-grid charm." +
                   "Look for the island-shaped street signs and the town square named after Rum Cay native Sir Milo Butler, " +
                   "the first Governor-General of an independent Bahamas." +
                   "Best For: Strolling, local conch dishes, and chartering boats to nearby Conception Island National Park."
        },
        new Island()
        {
            Name = "Acklins",
            Slug= "acklins", 
            Image = "/images/acklins.jpg",
            Description = "A place far from all the noise.",
            Region = "Southern Bahamas",
            Capital = "Spring Point", 
            Attractions = [], 
            Text = "<strong>The Bight of Acklins</strong>"+"<br />" +
                   "This massive, shallow turquoise lagoon separates Acklins from neighboring Crooked Island " +
                   "and is the centerpiece of the region.<br />"+"<br />"+ 
                   "<strong>Pompey Bay Beach & Lucayan Sites</strong>"+"<br />"+
                   "Located just south of Spring Point, " +
                   "this stretch of coastline combines pristine white sand with significant archaeological history."+"<br />"+"<br />"+
                   "<strong>Castle Island Lighthouse</strong>"+"<br />"+
                   "Perched at the rugged, southernmost tip of the Acklins chain," +
                   "Castle Island is a remote, uninhabited cay steeped in maritime lore."
        },
        new Island()
        {
            Name = "Long Island",
            Slug = "longisland",
            Image = "/images/long-island.jpg",
            Description = "Home of the Conchy Joe, and the best mutton in The Bahamas.",
            Region = "Central Bahamas",
            Capital = "Clarence Town",
            Attractions = [],
            Text = "<strong>Dean’s Blue Hole</strong>" +"<br />"+
                   "Located in a sheltered bay just west of Clarence Town," +
                   "Dean’s Blue Hole is the world’s third-deepest marine blue hole, plunging 663 feet (202 meters) beneath the ocean surface.<br />" +"<br />"+
                   "<strong>Cape Santa Maria Beach</strong>" +"<br />"+
                   "Situated at the northern tip of Long Island near Seymour's," +
                   "this four-mile stretch of coastline is widely regarded as one of the most pristine beaches in The Bahamas.<br />" +"<br />"+
                   "<strong>Hamilton’s Cave</strong>" +"<br />"+
                   "Found near the settlement of Hamilton’s in the central part of the island, this is the largest cave system in The Bahamas."
        },
        new Island()
        {
            Name = "San Salvador",
            Slug    = "sansalvador",
            Image = "/images/San-salvador.jpg",
            Description = "The historic site of Christopher Columbus's 1492 landfall in the New World.",
            Region = "Central Bahamas",
            Capital = "Cockburn Town",
            Attractions= [],
            Text= "<strong>Landfall Park (Columbus Monument)</strong>" +"<br />"+
                  "Located along the western shoreline at Long Bay, " +
                  "this beachfront memorial marks the traditionally accepted spot where " +
                  "Christopher Columbus first came ashore in the Americas on October 12, 1492.<br />" +"<br />"+
                  "<strong>Dixon Hill Lighthouse</strong>" +"<br />"+
                  "Standing on the northeastern side of the island, Dixon Hill Lighthouse is one of the last remaining hand-operated, " +
                  "kerosene-lit lighthouses in the world.<br />" +"<br />"+
                  "<strong>Riding Rock Wall (Scuba Diving)</strong><br>" +
                  "San Salvador is world-renowned among scuba divers for its dramatic underwater topography, " +
                  "where the ocean floor drops off steeply just a short swim from shore."

        },
        new Island()
        {
            Name = "Andros",
            Slug = "andros",
            Image = "/images/andros.jpg",
            Description = "The island famous for crab in the streets and the world's third-largest barrier reef.",
            Region = "Central Bahamas",
            Capital = "Andros Town", // Note: Nicholl's Town is the main settlement in North Andros
            Attractions= [],
            Text="<strong>The Andros Barrier Reef</strong>" +"<br />"+
                 "Stretching more than 140 miles along the island's eastern coast, " +
                 "this is the third-largest barrier reef in the world and sits right alongside the Tongue of the Ocean, " +
                 "a massive underwater trench plunging over 6,000 feet deep.<br />"+"<br />" +
                 "<strong>Blue Holes National Park</strong>"+"<br />"+
                 "Andros has the highest concentration of blue holes in the world, " +
                 "and this protected park in North Andros preserves more than a dozen" +
                 "inland freshwater sinkholes surrounded by pine forest.<br />"+"<br />"+
                 "<strong>Henry Morgan’s Cave (Morgan's Bluff)</strong>"+"<br />"+
                 "Located near the northern tip of the island at Morgan’s Bluff, " +
                 "this limestone cavern is steeped in 17th-century pirate folklore."
        },
        new Island()
        {
            Name = "Exuma",
            Slug    = "exuma",
            Image = "/images/exuma.jpg",
            Description = "The island with the most beautiful waters, swimming pigs, and iguanas.",
            Region = "Central Bahamas",
            Capital = "George Town",
            Attractions= [],
            Text="<strong>Pig Beach (Big Major Cay)</strong>" +"<br />"+
                 "Located on an uninhabited island near Staniel Cay, " +
                 "Big Major Cay is world-famous for its colony of friendly, wild swimming pigs.<br />"+"<br />"+
                 "<strong>Thunderball Grotto</strong>"+"<br />"+
                 "Just off the coast of Staniel Cay, this hollowed-out limestone islet features a stunning underwater " +
                 "cave system made famous in the James Bond films Thunderball and Never Say Never Again.<br />"+"<br />"+
                 "<strong>Exuma Cays Land and Sea Park</strong>"+"<br />"+
                 "Spanning 176 square miles in the northern Exumas and headquartered at Warderick Wells Cay," +
                 " this was the world’s first land-and-sea marine reserve."
        },
        new Island()
        {
            Name = "Grand Bahama",
            Slug = "grandbahama",    
            Image = "/images/grand-bahama.jpg",
            Description = "The second main island, known for its national parks and Lucayan heritage.",
            Region = "Northern Bahamas",
            Capital = "Freeport",
            Attractions = [],
            Text = "<strong>Lucayan National Park</strong>"+"<br />"+
                   "Located on the island's southern coast about 25 miles east of Freeport, " +
                   "this 40-acre park preserves all six of Grand Bahama’s distinct ecological zones in one place.<br />"+"<br />"+
                   "<strong>Garden of the Groves.</strong>"+"<br />"+
                   "Situated in Freeport, this 12-acre botanical sanctuary offers a tranquil retreat filled with winding trails," +
                   "cascading waterfalls, and tropical flora.<br />"+"<br />"+
                   "<strong>Port Lucaya Marketplace</strong>"+"<br />"+
                   "Set along a bustling waterfront marina in Freeport, Port Lucaya Marketplace is the island’s main hub for shopping," +
                   "dining, and Bahamian culture."
        },
        new Island()
        {
            Name = "New Providence",
            Slug = "newprovidence",
            Image = "/images/nassau.jpg",
            Description = "The vibrant capital island of The Bahamas.",
            Region = "Central Bahamas",
            Capital = "Nassau",
            Attractions = [],
            Text = "<strong>Queen's Staircase</strong>" +"<br />"+
                   "What it is: A 102-foot, 65-step limestone walkway carved by enslaved laborers in 1793," +
                   "shaded by tropical greenery and a cascading waterfall." +
                   " Hours & Cost: Open 24 hours; free admission." +
                   " Tip: Wear shoes with good grip, as the worn stone steps get slick from waterfall spray.<br />" +"<br />"+
                   "<strong>Pirates Of Nassau</strong>"+"<br />"+
                   "• What it is: An interactive museum documenting Nassau's 18th-century pirate era," +
                   "complete with a full-scale walk-through replica of the ship Revenge." +
                   "• Hours & Cost: Mon–Fri 9:00 AM–5:00 PM, Sat–Sun 9:00 AM–3:00 PM; around $14 for adults and $7 for children." +
                   "• Tip: A great air-conditioned stop within walking distance of Bay Street and the cruise port.<br />"+"<br />"+
                   "<strong>Pompeii Museum</strong>"+"<br />"+
                   "• What it is: Housed in downtown's oldest surviving building, " +
                   "this museum chronicles Bahamian slavery and emancipation history through artifacts and multimedia exhibits." +
                   "• Hours & Cost: Mon–Wed & Fri–Sat 9:30 AM–4:30 PM, Thu 9:30 AM–1:00 PM; around $5 admission." +
                   "• Tip: Pairs well with a self-guided walking tour around nearby Parliament Square."
                   
        },
        new Island()
        {
            Name = "Eleuthera",
            Slug = "eleuthera",
            Image = "/images/Eleuthera.jpg",
            Description = "The island of pink sand and sweet pineapples.",
            Region = "Central Bahamas",
            Capital = "Governor's Harbour",
            Attractions = [],
            Text = "<strong>Glass Window Bridge</strong>" +"<br />"+
                   "Located near Gregory Town in northern Eleuthera," +
                   "this narrow strip of rock—just 30 feet wide at its skinniest point—is one of the few places on Earth where " +
                   "you can see two vastly different bodies of water separated by a single road.<br />"+"<br />"+
                   "<strong>Queen’s Bath (Hot Tubs)</strong>" +"<br />"+
                   "Situated less than a mile south of the Glass Window Bridge on the Atlantic side," +
                   "the Queen’s Bath is a series of natural tidal pools carved into the coastal limestone rock.<br />"+"<br />"+
                   "<strong>Pink Sands Beach (Harbour Island)</strong>" +"<br />"+
                   "Just a short water-taxi ride off the northern tip of Eleuthera lies Harbour Island," +
                   "home to a world-famous three-mile stretch of pale pink coastline."
        },
        new Island()
        {
            Name = "Abaco",
            Slug = "abaco",
            Image = "/images/Abaco.jpg",
            Description = "Abaco Ain't For Sissies — the boating and sailing capital of The Bahamas.",
            Region = "Northern Bahamas",
            Capital = "Marsh Harbour",
            Attractions = [],
            Text = "<strong>Elbow Reef Lighthouse (Hope Town)</strong>" +"<br />"+
                   "Standing 89 feet tall on Elbow Cay, this iconic red-and-white candy-striped lighthouse is the visual symbol " +
                   "of The Abacos and one of the last remaining manual, kerosene-burning lighthouses in the world.<br />"+"<br />"+
                   "<strong>New Plymouth (Green Turtle Cay)</strong>" +"<br />"+
                   "Located on Green Turtle Cay in the northern Abacos, " +
                   "this historic 18th-century Loyalist settlement offers " +
                   "colonial architecture, museums, and famous island hospitality.<br />"+"<br />"+
                   "<strong>Pelican Cays Land and Sea Park</strong>" +"<br/>"+
                   "Situated just south of Marsh Harbour between Great Abaco and Tilloo Cay," +
                   "this 2,100-acre marine reserve protects pristine coral gardens, underwater caves, and uninhabited cays."
        },
        new Island()
        {
            Name = "Inagua",
            Slug = "inagua",
            Image = "/images/inagua.jpg",
            Description = "The island of the flamingos and the southernmost island in The Bahamas.",
            Region = "Southern Bahamas",
            Capital = "Matthew Town",
            Attractions = [],
            Text = "<strong>Inagua National Park</strong>" +"<br />"+
                   "Covering nearly half of Great Inagua’s interior," +
                   " this expansive wetland and lake reserve is home to the world’s largest breeding colony of West Indian flamingos, " +
                   "with more than 60,000 birds residing in the park.<br />"+"<br />"+
                   "<strong>Matthew Town Lighthouse</strong>"+"<br />"+
                   "Standing 114 feet tall near the island's main settlement of Matthew Town," +
                   "this historic stone lighthouse has guided ships past the Windward Passage since 1870.<br />"+"<br />"+
                   "<strong>Morton Salt Pans & Salt Mountains</strong>"+"<br />"+
                   "Great Inagua is famous for producing over one million tons of sea salt annually " +
                   "using sun and wind evaporation across vast, shallow coastal pans."
        },
        new Island()
        {
            Name = "Bimini",
            Slug = "bimini",
            Image = "/images/bimini.jpg",
            Description = "The sportfishing capital of The Bahamas.",
            Region = "Northern Bahamas",
            Capital = "Alice Town",
            Attractions = [],
            Text = "<strong>Bimini Road (Road to Atlantis)</strong>" +"<br />"+
                   "Located just off the northwestern coast of North Bimini in about 18 feet of crystal-clear water," +
                   "this half-mile-long formation of massive rectangular " +
                   "limestone blocks is one of the Caribbean’s most famous underwater mysteries.<br />"+"<br />"+
                   "<strong>SS Sapona Shipwreck</strong>"+"<br />"+
                   "Sitting partially submerged in shallow turquoise water just south of South Bimini, " +
                   "this iconic concrete-hulled cargo ship ran aground during" +
                   "a 1926 hurricane after serving as a WWI troop transport and Prohibition-era rum-running warehouse.<br />"+"<br />"+
                   "<strong>Alice Town & Ernest Hemingway Heritage</strong>" +"<br />"+
                   "Stretching along the narrow spine of North Bimini, " +
                   "Alice Town is the island's lively cultural hub and the historic center of Bimini’s world-famous big-game fishing scene."
        },
        new Island()
        {
            Name = "Ragged Island",
            Slug = "raggedisland",
            Image = "/images/ragged-island.jpg",
            Description = "The seafaring island famous for bonefishing and salt ponds.",
            Region = "Southern Bahamas",
            Capital = "Duncan Town",
            Attractions = [],
            Text = "<strong>Salt Pond Hill & Historic Salt Flats</strong>" +"<br />"+
                   "Rising above the island’s sole settlement of Duncan Town, " +
                   "Salt Pond Hill is the highest vantage point on Ragged Island and " +
                   "overlooks the remnants of its 19th-century solar salt industry."+"<br />"+"<br />"+
                   "<strong>Duncan Town & Untouched Beaches</strong>" +"<br />"+
                   "Located on the southern end of the island, Duncan Town is a tiny," +
                   "tightly knit fishing village offering a rare glimpse into off-the-grid Bahamian island life."+"<br />"+"<br />"+
                   "<strong>The Jumentos Cays (Boating & Fishing)</strong>" +"<br />"+
                   "Stretching northward from Ragged Island toward the Exumas," +
                   "the Jumentos Cays form a 100-mile crescent of mostly uninhabited islands, sandbars, and coral reefs."
        },
        new Island()
        {
            Name = "Berry Islands",
            Slug = "berryislands",
            Image = "/images/berry-island.jpg",
            Description = "The fish bowl of The Bahamas.",
            Region = "Northern Bahamas",
            Capital = "Bullock's Harbour",
            Attractions = [],
            Text = "<strong>Hoffman’s Cay Blue Hole</strong>" +"<br />"+
                   "Located on the uninhabited Hoffman’s Cay near Great Harbour Cay, " +
                   "this massive inland circular sinkhole is surrounded by rugged limestone cliffs and lush coastal vegetation."+"<br />"+"<br />"+
                   "<strong>Great Harbour Cay Beach & Sugar Beach Caves</strong>"+"<br />"+
                   "Situated on the largest island in the chain,Great Harbour Cay offers seven miles of powder-soft," +
                   "virtually empty coastline alongside dramatic shoreline caverns."+"<br />"+"<br />"+
                   "<strong>Chub Cay & The Tongue of the Ocean</strong>" +"<br />"+
                   "At the southern tip of the Berry Islands, Chub Cay sits right on the edge of the Tongue of the Ocean" +
                   ", an underwater canyon plunging over 6,000 feet deep."
        },
        new Island()
        {
            Name = "Mayaguana",
            Slug = "mayaguana",
            Image = "/images/mayaguana.jpg",
            Description = "The least developed and easternmost island in The Bahamas.",
            Region = "Southern Bahamas",
            Capital = "Abraham's Bay",
            Attractions = [],
            Text = "<strong>Booby Cay</strong>" +"<br />"+
                   "Located just off the southeastern tip of Mayaguana near Betsy Bay," +
                   "Booby Cay is an uninhabited islet " +
                   "serving as a vital ecological sanctuary for rare Bahamian wildlife."+"<br />"+"<br />"+
                   "<strong>Horse Pond Beach (Abraham’s Bay)</strong>" +"<br />"+
                   "Stretching along the southern coast near the main settlement of Abraham’s Bay," +
                   "this sweeping crescent of white sand offers total seclusion and tranquil waters."+"<br />"+"<br />"+
                   "<strong>Northwest Point (Diving & Snorkeling)</strong>" +"<br />"+
                   "At the northwestern extremity of the island, Northwest Point features dramatic underwater drop-offs," +
                   "healthy coral gardens, and remnants of historic shipwrecks."
        },
        new Island()
        {
            Name = "Paradise Island",
            Slug    = "paradiseisland",
            Image = "/images/paradise-island.jpg",
            Description = "The island of relaxation and leisure in The Bahamas.",
            Region = "Central Bahamas",
            Capital = "Nassau",
            Attractions = [],
            Text = "<strong>Aquaventure & The Dig at Atlantis</strong>" +"<br />"+
                   "Spanning 141 acres at the centerpiece of the island," +
                   "Aquaventure is one of the largest water parks in the Caribbean, paired with massive open-air marine habitats."+"<br />"+"<br />"+
                   "<strong>Versailles Gardens & French Cloister</strong>" +"<br />"+
                   "Located on the grounds of The Ocean Club, these serene, " +
                   "multi-tiered gardens offer a peaceful contrast to the lively resort areas nearby."+"<br />"+"<br />"+
                   "<strong>Cabbage Beach</strong>"+"<br />"+
                   "Stretching nearly two miles along the island's northern shoreline, " +
                   "Cabbage Beach is Paradise Island’s premier public white-sand beach."
        }
    };
}