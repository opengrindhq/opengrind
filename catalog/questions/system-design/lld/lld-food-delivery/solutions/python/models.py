from dataclasses import dataclass, field

from lifecycle import ACCEPTED, PLACED, PREPARED, Lifecycle


@dataclass(eq=False)
class Restaurant:
    """One restaurant and its menu of prices."""

    name: str
    menu: dict = field(default_factory=dict)

    def add_item(self, item, cents):
        if not item or cents <= 0 or item in self.menu:
            return False
        self.menu[item] = cents
        return True

    def has(self, item):
        return item in self.menu

    def price(self, item):
        return self.menu[item]


@dataclass(eq=False)
class Order:
    """One order: what was bought, where it is in its lifecycle, who carries it and which offer it uses."""

    id: str
    customer: str
    restaurant: str
    items: list
    subtotal: int
    status: str = PLACED
    rider: object = None
    offer: object = None
    dropped_by: set = field(default_factory=set)

    def move(self, action):
        after = Lifecycle.next(self.status, action)
        if after is None:
            return False
        self.status = after
        return True

    def can_take_rider(self):
        return self.status in (ACCEPTED, PREPARED)

    def use_offer(self, offer):
        if self.offer is not None or self.status != PLACED:
            return False
        self.offer = offer
        return True


@dataclass(eq=False)
class Rider:
    """One delivery partner, and the order they carry, if any."""

    name: str
    order: object = None


@dataclass(frozen=True)
class Offer:
    """A discount code: a percent of the items, up to a cap."""

    code: str
    percent: int
    cap_cents: int

    def discount_on(self, subtotal):
        return min(subtotal * self.percent // 100, self.cap_cents)
