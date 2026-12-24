import bisect


class MyCalendar:
    def __init__(self):
        self.bookings = []  # (start, end) pairs in order of start; they never overlap

    def book(self, start_time, end_time):
        i = bisect.bisect_left(self.bookings, (start_time, end_time))  # the new event's place
        if i > 0:
            before_end = self.bookings[i - 1][1]
            if before_end > start_time:
                return False
        if i < len(self.bookings):
            after_start = self.bookings[i][0]
            if after_start < end_time:
                return False
        self.bookings.insert(i, (start_time, end_time))
        return True
