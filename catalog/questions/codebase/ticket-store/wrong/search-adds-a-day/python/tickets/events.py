"""Events, their seats, and the catalogue the search pages read."""
from . import dates


class Seat:
    def __init__(self, number):
        self.number = number
        self.order = None  # the order that bought it, once sold

    def is_free(self):
        return self.order is None


class Event:
    def __init__(self, event_id, when, starts, capacity, price):
        self.id = event_id
        self.when = when            # for the pages
        self.starts = starts        # in minutes, see dates.py
        self.capacity = capacity
        self.price = price          # in cents, for each seat
        self.seats = {number: Seat(number) for number in range(1, capacity + 1)}
        self.sold = 0

    def has_seat(self, number):
        return number in self.seats

    def is_free(self, number):
        return self.seats[number].is_free()

    def sell(self, number, order_number):
        self.seats[number].order = order_number
        self.sold += 1

    def release(self, number):
        self.seats[number].order = None
        self.sold -= 1

    def seats_left(self):
        return self.capacity - self.sold


class EventCatalog:
    def __init__(self):
        self._events = []   # in the order they were added
        self._by_id = {}

    def add(self, event):
        """Adds an event. An id already in the catalogue is left as it was."""
        if event.id in self._by_id:
            return False
        self._events.append(event)
        self._by_id[event.id] = event
        return True

    def get(self, event_id):
        return self._by_id.get(event_id)

    def between(self, first_day, last_day):
        """The events from first_day to last_day, both days included, earliest first.

        Raises DateError for a day that can't be read.
        """
        start = dates.parse_day(first_day)
        end = dates.parse_day(last_day) + dates.MINUTES_PER_DAY
        found = [event for event in self._events if start <= event.starts <= end]
        return earliest_first(found)


def earliest_first(events):
    """Events in the order they happen. Events at the same time keep the order they came in."""
    return sorted(events, key=lambda event: event.starts)
