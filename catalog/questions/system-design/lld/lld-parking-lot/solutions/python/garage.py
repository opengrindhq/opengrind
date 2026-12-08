from models import SIZES, Spot, Ticket


class Garage:
    def __init__(self, small, medium, large):
        counts = {"small": small, "medium": medium, "large": large}
        # In the order they are tried: smallest size first, then lowest number.
        self.spots = [Spot(f"{size[0].upper()}-{number}", size) for size in SIZES for number in range(1, counts[size] + 1)]
        self.by_name = {spot.name: spot for spot in self.spots}
        self.tickets = {}

    def admit(self, plate, size, at, picker):
        if plate in self.tickets or size not in SIZES:
            return None
        spot = picker.pick(self.spots, size)
        if spot is None:
            return None
        spot.taken = True
        self.tickets[plate] = Ticket(plate, spot, at)
        return self.tickets[plate]

    def release(self, plate):
        ticket = self.tickets.pop(plate, None)
        if ticket is not None:
            ticket.spot.taken = False
        return ticket

    def ticket_of(self, plate):
        return self.tickets.get(plate)

    def free_count(self, size):
        return sum(1 for spot in self.spots if spot.size == size and not spot.taken)

    def add_charger(self, name):
        if name in self.by_name:
            self.by_name[name].charger = True
