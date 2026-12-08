from sales import OpenToAll

FREE = 'free'
HELD = 'held'
SOLD = 'sold'


class Seat:
    def __init__(self, name):
        self.name = name
        self.state = FREE


class Waiter:
    def __init__(self, fan, count):
        self.fan = fan
        self.count = count


class Section:
    """A block of numbered seats with one price, and the line of fans waiting for it."""

    def __init__(self, name, count, price):
        self.name = name
        self.price = price
        self.seats = [Seat(f'{name}-{number}') for number in range(1, count + 1)]
        self.waitlist = []

    def free_count(self):
        return sum(1 for seat in self.seats if seat.state == FREE)

    def sold_count(self):
        return sum(1 for seat in self.seats if seat.state == SOLD)

    def take_lowest(self, count):
        """Marks the lowest free seats as held and returns them."""
        taken = []
        for seat in self.seats:
            if len(taken) == count:
                break
            if seat.state == FREE:
                seat.state = HELD
                taken.append(seat)
        return taken

    def free(self, given):
        for seat in given:
            seat.state = FREE


class Show:
    """One show: its sections and the rule of its sale."""

    def __init__(self, name):
        self.name = name
        self.sections = {}
        self.sale = OpenToAll()

    def revenue(self):
        return sum(section.sold_count() * section.price for section in self.sections.values())


class Hold:
    """Seats kept for one fan until a time."""

    def __init__(self, fan, section, seats, expires_at):
        self.fan = fan
        self.section = section
        self.seats = seats
        self.expires_at = expires_at

    def names(self):
        return [seat.name for seat in self.seats]
