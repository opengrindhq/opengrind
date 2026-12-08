/** The rules of one kind of auction: whether a bid counts, what outsiders see, and who wins. */
interface AuctionRule {
    boolean accepts(Auction auction, String bidder, long amount);

    /** The bid to show as the best, or null when there is none to show. */
    Bid visibleLeader(Auction auction);

    /** The winning bid, or null when there is none. */
    Bid winner(Auction auction);
}
