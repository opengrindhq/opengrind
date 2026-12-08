from listings import Listings
from rules import EnglishRule, SealedRule


class AuctionHouse:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.listings = Listings()
        self.english = EnglishRule()
        self.sealed = SealedRule()

    def list_item(self, seller, start_price, end_time):
        return self._id(self.listings.create(seller, start_price, end_time, self.english))

    def list_sealed(self, seller, start_price, end_time):
        return self._id(self.listings.create(seller, start_price, end_time, self.sealed))

    def place_bid(self, item, bidder, amount, at):
        return self.listings.bid(item, bidder, amount, at)

    def highest_bid(self, item):
        bid = self.listings.leader(item)
        return 0 if bid is None else bid.amount

    def leader(self, item):
        bid = self.listings.leader(item)
        return "" if bid is None else bid.bidder

    def bid_count(self, item):
        return self.listings.bid_count(item)

    def close(self, item, at):
        bid = self.listings.close(item, at)
        return "" if bid is None else bid.bidder

    def sale_price(self, item):
        return self.listings.price(item)

    @staticmethod
    def _id(auction):
        return "" if auction is None else auction.id
