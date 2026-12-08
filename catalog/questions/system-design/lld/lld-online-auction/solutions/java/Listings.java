import java.util.LinkedHashMap;
import java.util.Map;

/** Owns the auctions and runs the checks every bid shares, whatever the kind of auction. */
class Listings {
    private final Map<String, Auction> auctions = new LinkedHashMap<>();

    Auction create(String seller, long startPrice, long endTime, AuctionRule rule) {
        if (seller.isEmpty() || startPrice < 1 || endTime < 1) {
            return null;
        }
        String id = "I-" + (auctions.size() + 1);
        Auction auction = new Auction(id, seller, startPrice, endTime, rule);
        auctions.put(id, auction);
        return auction;
    }

    boolean bid(String item, String bidder, long amount, long at) {
        Auction auction = auctions.get(item);
        if (auction == null || bidder.isEmpty() || bidder.equals(auction.seller) || amount <= 0) {
            return false;
        }
        if (auction.closed || at > auction.endTime) {
            return false;
        }
        if (!auction.rule.accepts(auction, bidder, amount)) {
            return false;
        }
        auction.bids.add(new Bid(bidder, amount, at));
        return true;
    }

    Bid leader(String item) {
        Auction auction = auctions.get(item);
        return auction == null ? null : auction.rule.visibleLeader(auction);
    }

    int bidCount(String item) {
        Auction auction = auctions.get(item);
        return auction == null ? 0 : auction.bids.size();
    }

    Bid close(String item, long at) {
        Auction auction = auctions.get(item);
        if (auction == null) {
            return null;
        }
        if (!auction.closed) {
            if (at <= auction.endTime) {
                return null;
            }
            auction.closed = true;
            auction.winner = auction.rule.winner(auction);
        }
        return auction.winner;
    }

    long price(String item) {
        Auction auction = auctions.get(item);
        return auction == null || auction.winner == null ? 0 : auction.winner.amount;
    }
}
