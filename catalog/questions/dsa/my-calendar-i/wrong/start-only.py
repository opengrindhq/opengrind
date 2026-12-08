class MyCalendar:
    # Wrong on purpose: only checks whether the new start falls inside a booking.
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        for s, e in self.bookings:
            if s <= start_time < e:
                return False
        self.bookings.append((start_time, end_time))
        return True
