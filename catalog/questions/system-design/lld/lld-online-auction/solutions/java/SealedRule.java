/** Sealed bids: one bid each, nothing shown until the close, highest wins and ties go to the earlier time. */
class SealedRule implements AuctionRule {
    @Override
    public boolean accepts(Auction auction, String bidder, long amount) {
        if (amount < auction.startPrice) {
            return false;
        }
        for (Bid bid : auction.bids) {
            if (bid.bidder.equals(bidder)) {
                return false;
            }
        }
        return true;
    }

    @Override
    public Bid visibleLeader(Auction auction) {
        return auction.closed ? auction.winner : null;
    }

    @Override
    public Bid winner(Auction auction) {
        Bid best = null;
        for (Bid bid : auction.bids) {
            if (best == null || bid.amount > best.amount || (bid.amount == best.amount && bid.at < best.at)) {
                best = bid;
            }
        }
        return best;
    }
}
