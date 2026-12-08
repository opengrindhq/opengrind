class Job:
    """One job: its schedule, where it is in its life, and how its runs ended."""

    def __init__(self, name, seq, schedule):
        self.name = name
        self.seq = seq  # the order it was scheduled in, which breaks ties
        self.schedule = schedule
        self.state = "waiting"
        self.due = schedule.first()
        self.next_regular = -1
        self.worker = 0
        self.runs = 0
        self.failures = 0
        self.results = []

    def start(self, now, worker):
        self.state = "running"
        self.worker = worker
        self.runs += 1
        self.next_regular = self.schedule.next_after(now)
