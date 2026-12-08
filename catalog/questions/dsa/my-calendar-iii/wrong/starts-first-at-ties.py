class MyCalendarThree:
    def __init__(self):
        self.events = []

    def book(self, start_time, end_time):
        self.events.append((start_time, 1))
        self.events.append((end_time, -1))
        self.events.sort(key=lambda e: (e[0], -e[1]))
        running = best = 0
        for _, change in self.events:
            running += change
            best = max(best, running)
        return best
