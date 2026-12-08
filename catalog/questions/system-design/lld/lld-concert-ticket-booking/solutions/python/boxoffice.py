from models import FREE, HELD, SOLD, Hold, Section, Show, Waiter
from sales import GeneralSale, PresaleSale


class BoxOffice:
    """The one place where seats change state, so a seat is never in two places."""

    def __init__(self, hold_minutes):
        self.hold_minutes = hold_minutes
        self.shows = {}
        self.holds = {}
        self.waiting = {}

    def add_section(self, show, section, seats, price_cents):
        if not show or not section or seats < 1 or price_cents < 0:
            return False
        found = self.shows.get(show)
        if found is not None and section in found.sections:
            return False
        if found is None:
            found = Show(show)
            self.shows[show] = found
        found.sections[section] = Section(section, seats, price_cents)
        return True

    def set_sale(self, show, kind, opens, closes):
        found = self.shows.get(show)
        if found is None or opens >= closes:
            return False
        if kind == 'general':
            found.sale = GeneralSale(opens, closes)
        elif kind == 'presale':
            found.sale = PresaleSale(opens, closes)
        else:
            return False
        return True

    def add_presale_fan(self, show, fan):
        found = self.shows.get(show)
        if found is None or not fan:
            return False
        return found.sale.add_fan(fan)

    def hold(self, fan, show, section, count, at):
        self.tick(at)
        found = self.eligible(fan, show, section, count, at)
        if found is None or found.waitlist or found.free_count() < count:
            return []
        made = Hold(fan, found, found.take_lowest(count), at + self.hold_minutes)
        self.holds[fan] = made
        return made.names()

    def buy(self, fan, at):
        self.tick(at)
        made = self.holds.pop(fan, None)
        if made is None:
            return []
        for seat in made.seats:
            seat.state = SOLD
        return made.names()

    def release(self, fan, at):
        self.tick(at)
        made = self.holds.pop(fan, None)
        if made is None:
            return 0
        made.section.free(made.seats)
        self.serve(made.section, at)
        return len(made.seats)

    def held(self, fan, at):
        self.tick(at)
        made = self.holds.get(fan)
        return [] if made is None else made.names()

    def free_seats(self, show, section, at):
        self.tick(at)
        found = self.find(show, section)
        return 0 if found is None else found.free_count()

    def revenue(self, show):
        found = self.shows.get(show)
        return 0 if found is None else found.revenue()

    def join_waitlist(self, fan, show, section, count, at):
        self.tick(at)
        found = self.eligible(fan, show, section, count, at)
        if found is None or count > len(found.seats):
            return 0
        if not found.waitlist and found.free_count() >= count:
            return 0
        found.waitlist.append(Waiter(fan, count))
        self.waiting[fan] = found
        return len(found.waitlist)

    def waitlist_position(self, fan, at):
        self.tick(at)
        found = self.waiting.get(fan)
        if found is None:
            return 0
        for index, waiter in enumerate(found.waitlist):
            if waiter.fan == fan:
                return index + 1
        return 0

    def leave_waitlist(self, fan, at):
        self.tick(at)
        found = self.waiting.pop(fan, None)
        if found is None:
            return False
        found.waitlist = [w for w in found.waitlist if w.fan != fan]
        self.serve(found, at)
        return True

    def find(self, show, section):
        found = self.shows.get(show)
        return None if found is None else found.sections.get(section)

    def eligible(self, fan, show, section, count, at):
        """The section if this request is well formed and the sale lets the fan in, else None."""
        found = self.find(show, section)
        if not fan or count < 1 or found is None:
            return None
        if fan in self.holds or fan in self.waiting:
            return None
        return found if self.shows[show].sale.allows(fan, at) else None

    def tick(self, at):
        """Gives back the seats of every hold that is over, then serves the lines of the sections that got seats."""
        touched = []
        for made in list(self.holds.values()):
            if made.expires_at <= at:
                del self.holds[made.fan]
                made.section.free(made.seats)
                if made.section not in touched:
                    touched.append(made.section)
        for section in touched:
            self.serve(section, at)

    def serve(self, section, at):
        """Serves the line from the front and stops at the first waiter who does not fit."""
        while section.waitlist:
            head = section.waitlist[0]
            if section.free_count() < head.count:
                return
            section.waitlist.pop(0)
            del self.waiting[head.fan]
            self.holds[head.fan] = Hold(head.fan, section, section.take_lowest(head.count), at + self.hold_minutes)
