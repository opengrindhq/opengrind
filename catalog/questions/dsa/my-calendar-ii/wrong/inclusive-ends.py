class MyCalendarTwo:
    # Wrong on purpose: an event that only touches a double-covered stretch at its end is refused.
    def __init__(self):
        self.bookings = []
        self.doubles = []

    def book(self, start_time, end_time):
        for s, e in self.doubles:
            if s <= end_time and start_time <= e:
                return False
        for s, e in self.bookings:
            lo, hi = max(s, start_time), min(e, end_time)
            if lo < hi:
                self.doubles.append((lo, hi))
        self.bookings.append((start_time, end_time))
        return True
