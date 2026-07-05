using AbbyVorsterCustomerTracker.Models;

namespace AbbyVorsterCustomerTracker.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            context.Customers.RemoveRange(context.Customers);
            context.SaveChanges();

            var customers = new[]
            {
                new Customer
                {
                    Name = "Acme Corporation",
                    Address = "123 Main Street, Dublin",
                    TelephoneNumber = "+353 1 234 5678",
                    ContactPersonName = "Sinead O'Connor",
                    ContactPersonEmail = "sinead.oconnor@acme.ie",
                    VatNumber = "IE1234567A"
                },
                new Customer
                {
                    Name = "North Star Ltd",
                    Address = "54 Market Road, Cork",
                    TelephoneNumber = "+353 21 555 1234",
                    ContactPersonName = "Liam Murphy",
                    ContactPersonEmail = "liam.murphy@northstar.ie",
                    VatNumber = "IE7654321B"
                },
                new Customer
                {
                    Name = "Blue Sky Services",
                    Address = "9 Willow Lane, Galway",
                    TelephoneNumber = "+353 91 321 9876",
                    ContactPersonName = "Aoife Byrne",
                    ContactPersonEmail = "aoife.byrne@bluesky.ie",
                    VatNumber = "IE1112223C"
                },
                new Customer
                {
                    Name = "Apex Digital",
                    Address = "22 Pearse Street, Dublin",
                    TelephoneNumber = "+353 1 555 0101",
                    ContactPersonName = "Emma Nolan",
                    ContactPersonEmail = "emma.nolan@apexdigital.ie",
                    VatNumber = "IE2223334D"
                },
                new Customer
                {
                    Name = "Harbor Logistics",
                    Address = "88 Dock Road, Waterford",
                    TelephoneNumber = "+353 51 444 5566",
                    ContactPersonName = "Patrick Walsh",
                    ContactPersonEmail = "patrick.walsh@harborlogistics.ie",
                    VatNumber = "IE3334445E"
                },
                new Customer
                {
                    Name = "Golden Vale Farms",
                    Address = "14 Clover Avenue, Tipperary",
                    TelephoneNumber = "+353 62 777 8899",
                    ContactPersonName = "Nora Kelly",
                    ContactPersonEmail = "nora.kelly@goldenvale.ie",
                    VatNumber = "IE4445556F"
                },
                new Customer
                {
                    Name = "Summit Energy",
                    Address = "5 Hilltop Close, Kilkenny",
                    TelephoneNumber = "+353 56 123 4567",
                    ContactPersonName = "Declan Ryan",
                    ContactPersonEmail = "declan.ryan@summitenergy.ie",
                    VatNumber = "IE5556667G"
                },
                new Customer
                {
                    Name = "Riverstone Retail",
                    Address = "77 Quay Street, Limerick",
                    TelephoneNumber = "+353 61 987 6543",
                    ContactPersonName = "Ciara O'Sullivan",
                    ContactPersonEmail = "ciara.osullivan@riverstone.ie",
                    VatNumber = "IE6667778H"
                },
                new Customer
                {
                    Name = "Midland Tools",
                    Address = "3 Main Street, Athlone",
                    TelephoneNumber = "+353 90 111 2233",
                    ContactPersonName = "John Duffy",
                    ContactPersonEmail = "john.duffy@midlandtools.ie",
                    VatNumber = "IE7778889I"
                },
                new Customer
                {
                    Name = "Cedar Health",
                    Address = "41 St. John's Road, Cork",
                    TelephoneNumber = "+353 21 222 3344",
                    ContactPersonName = "Megan Clarke",
                    ContactPersonEmail = "megan.clarke@cedarhealth.ie",
                    VatNumber = "IE8889990J"
                },
                new Customer
                {
                    Name = "Brighton Tech",
                    Address = "19 George's Quay, Dublin",
                    TelephoneNumber = "+353 1 333 4455",
                    ContactPersonName = "Eoin Flynn",
                    ContactPersonEmail = "eoin.flynn@brightontech.ie",
                    VatNumber = "IE9990001K"
                },
                new Customer
                {
                    Name = "Pine & Co",
                    Address = "60 Castlebar Road, Mayo",
                    TelephoneNumber = "+353 94 555 6677",
                    ContactPersonName = "Rachel Moran",
                    ContactPersonEmail = "rachel.moran@pineco.ie",
                    VatNumber = "IE0001112L"
                },
                new Customer
                {
                    Name = "Atlas Construction",
                    Address = "12 High Street, Dundalk",
                    TelephoneNumber = "+353 42 666 7788",
                    ContactPersonName = "David Byrne",
                    ContactPersonEmail = "david.byrne@atlasconstruct.ie",
                    VatNumber = "IE1112223M"
                },
                new Customer
                {
                    Name = "Lark Finance",
                    Address = "8 College Green, Dublin",
                    TelephoneNumber = "+353 1 777 8899",
                    ContactPersonName = "Sarah Hughes",
                    ContactPersonEmail = "sarah.hughes@larkfinance.ie",
                    VatNumber = "IE2223334N"
                },
                new Customer
                {
                    Name = "Vale Manufacturing",
                    Address = "99 Factory Lane, Clare",
                    TelephoneNumber = "+353 65 444 5566",
                    ContactPersonName = "Tomás Moore",
                    ContactPersonEmail = "tomas.moore@valemanufacturing.ie",
                    VatNumber = "IE3334445O"
                },
                new Customer
                {
                    Name = "Nova Interiors",
                    Address = "27 Oak Park, Sligo",
                    TelephoneNumber = "+353 71 123 4567",
                    ContactPersonName = "Laura Quinn",
                    ContactPersonEmail = "laura.quinn@novainteriors.ie",
                    VatNumber = "IE4445556P"
                },
                new Customer
                {
                    Name = "Westgate Media",
                    Address = "16 Church Avenue, Wexford",
                    TelephoneNumber = "+353 53 987 6543",
                    ContactPersonName = "Conor Fitzpatrick",
                    ContactPersonEmail = "conor.fitzpatrick@westgatemedia.ie",
                    VatNumber = "IE5556667Q"
                },
                new Customer
                {
                    Name = "Evergreen Supplies",
                    Address = "31 Market Square, Kildare",
                    TelephoneNumber = "+353 45 111 2233",
                    ContactPersonName = "Fiona Doyle",
                    ContactPersonEmail = "fiona.doyle@evergreensupplies.ie",
                    VatNumber = "IE6667778R"
                },
                new Customer
                {
                    Name = "Horizon Education",
                    Address = "6 School Road, Carlow",
                    TelephoneNumber = "+353 59 222 3344",
                    ContactPersonName = "Aaron Murphy",
                    ContactPersonEmail = "aaron.murphy@horizoneducation.ie",
                    VatNumber = "IE7778889S"
                },
                new Customer
                {
                    Name = "Crestline Pharmacy",
                    Address = "45 Main Street, Naas",
                    TelephoneNumber = "+353 45 333 4455",
                    ContactPersonName = "Aoibhín O'Leary",
                    ContactPersonEmail = "aoibhin.oleary@crestlinepharmacy.ie",
                    VatNumber = "IE8889990T"
                },
                new Customer
                {
                    Name = "Northwind Imports",
                    Address = "71 Harbour Road, Galway",
                    TelephoneNumber = "+353 91 444 5566",
                    ContactPersonName = "Seán Casey",
                    ContactPersonEmail = "sean.casey@northwindimports.ie",
                    VatNumber = "IE9990001U"
                },
                new Customer
                {
                    Name = "Silverline Consulting",
                    Address = "10 Park Lane, Drogheda",
                    TelephoneNumber = "+353 41 555 6677",
                    ContactPersonName = "Niamh Brennan",
                    ContactPersonEmail = "niamh.brennan@silverlineconsulting.ie",
                    VatNumber = "IE0001112V"
                },
                new Customer
                {
                    Name = "Briarwood Estates",
                    Address = "55 Greenway, Kilkenny",
                    TelephoneNumber = "+353 56 666 7788",
                    ContactPersonName = "Pauline King",
                    ContactPersonEmail = "pauline.king@briarwoodestates.ie",
                    VatNumber = "IE1112223W"
                },
                new Customer
                {
                    Name = "Marlowe Insurance",
                    Address = "2 Trinity Court, Dublin",
                    TelephoneNumber = "+353 1 888 9999",
                    ContactPersonName = "Cian O'Brien",
                    ContactPersonEmail = "cian.obrien@marloweinsurance.ie",
                    VatNumber = "IE2223334X"
                },
                new Customer
                {
                    Name = "Stonebridge Cafe",
                    Address = "18 Market Street, Ennis",
                    TelephoneNumber = "+353 65 777 8899",
                    ContactPersonName = "Katherine Lane",
                    ContactPersonEmail = "katherine.lane@stonebridgecafe.ie",
                    VatNumber = "IE3334445Y"
                },
                new Customer
                {
                    Name = "Greenfield Bio",
                    Address = "29 Meadow Lane, Offaly",
                    TelephoneNumber = "+353 57 123 4567",
                    ContactPersonName = "Rory McCarthy",
                    ContactPersonEmail = "rory.mccarthy@greenfieldbio.ie",
                    VatNumber = "IE4445556Z"
                },
                new Customer
                {
                    Name = "Kestrel Travel",
                    Address = "14 O'Connell Street, Cork",
                    TelephoneNumber = "+353 21 987 6543",
                    ContactPersonName = "Shannon Ward",
                    ContactPersonEmail = "shannon.ward@kestreltravel.ie",
                    VatNumber = "IE5556667AA"
                },
                new Customer
                {
                    Name = "Dunluce Design",
                    Address = "63 Newtownards Road, Belfast",
                    TelephoneNumber = "+353 28 111 2233",
                    ContactPersonName = "Oliver Grant",
                    ContactPersonEmail = "oliver.grant@dunlucedesign.ie",
                    VatNumber = "IE6667778AB"
                }
            };

            context.Customers.AddRange(customers);
            context.SaveChanges();
        }
    }
}
