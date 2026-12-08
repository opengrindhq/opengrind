import java.util.ArrayList;
import java.util.List;

class Auction {
    final String id;
    final String seller;
    final long startPrice;
    final long endTime;
    final AuctionRule rule;
    final List<Bid> bids = new ArrayList<>();
    boolean closed = false;
    Bid winner = null;

    Auction(String id, String seller, long startPrice, long endTime, AuctionRule rule) {
        this.id = id;
        this.seller = seller;
        this.startPrice = startPrice;
        this.endTime = endTime;
        this.rule = rule;
    }
}
