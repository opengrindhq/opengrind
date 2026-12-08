from dataclasses import dataclass

SIZES = ("small", "medium", "large")  # smallest first


@dataclass(eq=False)
class Compartment:
    name: str
    size: str
    ticket: object = None

    def is_free(self):
        return self.ticket is None

    def fits(self, parcel_size):
        return SIZES.index(self.size) >= SIZES.index(parcel_size)


@dataclass(eq=False)
class Ticket:
    parcel: str
    compartment: Compartment
    since: int
    code: str = ""
