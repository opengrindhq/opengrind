/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class AuctionHouse {
    private final Listings listings = new Listings();
    private final AuctionRule english = new EnglishRule();
    private final AuctionRule sealed = new SealedRule();

    public AuctionHouse() {
    }

    public String listItem(String seller, long startPrice, long endTime) {
        return id(listings.create(seller, startPrice, endTime, english));
    }

    public String listSealed(String seller, long startPrice, long endTime) {
        return id(listings.create(seller, startPrice, endTime, sealed));
    }

    public boolean placeBid(String item, String bidder, long amount, long at) {
        return listings.bid(item, bidder, amount, at);
    }

    public long highestBid(String item) {
        Bid bid = listings.leader(item);
        return bid == null ? 0 : bid.amount;
    }

    public String leader(String item) {
        Bid bid = listings.leader(item);
        return bid == null ? "" : bid.bidder;
    }

    public int bidCount(String item) {
        return listings.bidCount(item);
    }

    public String close(String item, long at) {
        Bid bid = listings.close(item, at);
        return bid == null ? "" : bid.bidder;
    }

    public long salePrice(String item) {
        return listings.price(item);
    }

    private static String id(Auction auction) {
        return auction == null ? "" : auction.id;
    }
}
