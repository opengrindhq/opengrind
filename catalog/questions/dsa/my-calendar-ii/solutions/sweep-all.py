class MyCalendarTwo:
    def __init__(self):
        self.bookings = []

    def book(self, start_time, end_time):
        # Sweep the start and end moments of every event, the new one included. At the same moment an end
        # sorts before a start, so an event that starts where another ends isn't counted as overlapping it.
        steps = []
        for s, e in self.bookings + [(start_time, end_time)]:
            steps.append((s, 1))
            steps.append((e, -1))
        steps.sort()
        open_events = 0
        for moment, change in steps:
            open_events += change
            if open_events >= 3:
                return False
        self.bookings.append((start_time, end_time))
        return True
