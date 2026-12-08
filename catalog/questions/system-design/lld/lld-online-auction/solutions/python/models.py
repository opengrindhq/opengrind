from dataclasses import dataclass, field


@dataclass
class Bid:
    bidder: str
    amount: int
    at: int


@dataclass
class Auction:
    id: str
    seller: str
    start_price: int
    end_time: int
    rule: object  # the rule of this kind of auction
    bids: list = field(default_factory=list)
    closed: bool = False
    winner: object = None
