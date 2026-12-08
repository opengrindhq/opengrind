class Bid {
    final String bidder;
    final long amount;
    final long at;

    Bid(String bidder, long amount, long at) {
        this.bidder = bidder;
        this.amount = amount;
        this.at = at;
    }
}
