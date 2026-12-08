from dataclasses import dataclass

SIZES = ("small", "medium", "large")  # smallest first


@dataclass
class Spot:
    name: str
    size: str
    charger: bool = False
    taken: bool = False

    def fits(self, vehicle_size):
        return SIZES.index(self.size) >= SIZES.index(vehicle_size)


@dataclass
class Ticket:
    plate: str
    spot: Spot
    since: int
