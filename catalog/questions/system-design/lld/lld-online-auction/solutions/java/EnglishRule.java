/** Open bidding: each bid must beat the last, everyone sees the best, and the last bid wins. */
class EnglishRule implements AuctionRule {
    @Override
    public boolean accepts(Auction auction, String bidder, long amount) {
        if (auction.bids.isEmpty()) {
            return amount >= auction.startPrice;
        }
        return amount > auction.bids.get(auction.bids.size() - 1).amount;
    }

    @Override
    public Bid visibleLeader(Auction auction) {
        return last(auction);
    }

    @Override
    public Bid winner(Auction auction) {
        return last(auction);
    }

    private static Bid last(Auction auction) {
        return auction.bids.isEmpty() ? null : auction.bids.get(auction.bids.size() - 1);
    }
}
