class MyCalendar:
    # Wrong on purpose: counts a booking that ends exactly where the new one starts as an overlap.
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        for s, e in self.bookings:
            if s <= end_time and start_time <= e:
                return False
        self.bookings.append((start_time, end_time))
        return True
