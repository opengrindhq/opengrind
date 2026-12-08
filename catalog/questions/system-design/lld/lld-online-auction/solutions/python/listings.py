from models import Auction, Bid


class Listings:
    """Owns the auctions and runs the checks every bid shares, whatever the kind of auction."""

    def __init__(self):
        self.auctions = {}

    def create(self, seller, start_price, end_time, rule):
        if not seller or start_price < 1 or end_time < 1:
            return None
        auction_id = f"I-{len(self.auctions) + 1}"
        auction = Auction(auction_id, seller, start_price, end_time, rule)
        self.auctions[auction_id] = auction
        return auction

    def bid(self, item, bidder, amount, at):
        auction = self.auctions.get(item)
        if auction is None or not bidder or bidder == auction.seller or amount <= 0:
            return False
        if auction.closed or at > auction.end_time:
            return False
        if not auction.rule.accepts(auction, bidder, amount):
            return False
        auction.bids.append(Bid(bidder, amount, at))
        return True

    def leader(self, item):
        auction = self.auctions.get(item)
        return None if auction is None else auction.rule.visible_leader(auction)

    def bid_count(self, item):
        auction = self.auctions.get(item)
        return 0 if auction is None else len(auction.bids)

    def close(self, item, at):
        auction = self.auctions.get(item)
        if auction is None:
            return None
        if not auction.closed:
            if at <= auction.end_time:
                return None
            auction.closed = True
            auction.winner = auction.rule.winner(auction)
        return auction.winner

    def price(self, item):
        auction = self.auctions.get(item)
        return 0 if auction is None or auction.winner is None else auction.winner.amount
