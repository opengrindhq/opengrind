import bisect


class MyCalendar:
    def __init__(self):
        self.bookings = []  # (start, end) pairs in order of start; they never overlap

    def book(self, start_time, end_time):
        i = bisect.bisect_left(self.bookings, (start_time, end_time))
        if i > 0 and self.bookings[i - 1][1] > start_time:
            return False
        if i < len(self.bookings) and self.bookings[i][0] < end_time:
            return False
        self.bookings.insert(i, (start_time, end_time))
        return True
