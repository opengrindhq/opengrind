class MyCalendarThree:
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        self.bookings.append((start_time, end_time))
        best = 0
        for p, _ in self.bookings:
            covering = sum(1 for s, e in self.bookings if s <= p < e)
            best = max(best, covering)
        return best
