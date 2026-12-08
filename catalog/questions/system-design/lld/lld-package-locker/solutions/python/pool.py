from models import SIZES, Compartment


class Pool:
    """The compartments, in the order they are tried: smallest size first, then lowest number."""

    def __init__(self, small, medium, large):
        counts = {"small": small, "medium": medium, "large": large}
        self.compartments = [
            Compartment(f"{size[0].upper()}-{number}", size) for size in SIZES for number in range(1, counts[size] + 1)
        ]

    def find_free(self, parcel_size):
        return next((c for c in self.compartments if c.is_free() and c.fits(parcel_size)), None)

    def free_count(self, size):
        return sum(1 for c in self.compartments if c.size == size and c.is_free())
