class EnglishRule:
    """Open bidding: each bid must beat the last, everyone sees the best, and the last bid wins."""

    def accepts(self, auction, bidder, amount):
        if not auction.bids:
            return amount >= auction.start_price
        return amount > auction.bids[-1].amount

    def visible_leader(self, auction):
        return auction.bids[-1] if auction.bids else None

    def winner(self, auction):
        return auction.bids[-1] if auction.bids else None


class SealedRule:
    """Sealed bids: one bid each, nothing shown until the close, highest wins and ties go to the earlier time."""

    def accepts(self, auction, bidder, amount):
        if amount < auction.start_price:
            return False
        return all(b.bidder != bidder for b in auction.bids)

    def visible_leader(self, auction):
        return auction.winner if auction.closed else None

    def winner(self, auction):
        best = None
        for bid in auction.bids:
            if best is None or bid.amount > best.amount or (bid.amount == best.amount and bid.at < best.at):
                best = bid
        return best
