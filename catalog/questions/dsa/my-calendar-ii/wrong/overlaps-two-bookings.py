class MyCalendarTwo:
    # Wrong on purpose: refuses any event that overlaps two bookings, even when those two never overlap each other.
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        hits = sum(1 for s, e in self.bookings if s < end_time and start_time < e)
        if hits >= 2:
            return False
        self.bookings.append((start_time, end_time))
        return True
