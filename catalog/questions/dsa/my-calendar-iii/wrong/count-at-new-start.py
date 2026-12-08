class MyCalendarThree:
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        self.bookings.append((start_time, end_time))
        return sum(1 for s, e in self.bookings if s <= start_time < e)
