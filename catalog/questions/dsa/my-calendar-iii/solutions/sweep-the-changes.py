class MyCalendarThree:
    def __init__(self):
        # (time, change): a start is +1 and an end is -1. At the same time, -1 sorts first.
        self.changes = []

    def book(self, start_time, end_time):
        self.changes.append((start_time, 1))
        self.changes.append((end_time, -1))
        self.changes.sort()
        running = best = 0
        for time, change in self.changes:
            running += change
            best = max(best, running)
        return best
