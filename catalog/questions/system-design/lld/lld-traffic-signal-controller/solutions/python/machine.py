from junction import APPROACHES

GREEN = "green"
YELLOW = "yellow"
CLEARANCE = "clearance"
WALK = "walk"


class Machine:
    """The state machine: which step the junction is in and when that step ends."""

    def __init__(self, timing, plan):
        self.timing = timing
        self.plan = plan
        self.next_plan = None
        self.phase = 0
        self.step = GREEN
        self.ends = timing.green
        self.walk_waiting = False

    def _advance(self, now):
        while now >= self.ends:
            at = self.ends
            if self.step == GREEN:
                self.step = YELLOW
                self.ends = at + self.timing.yellow
            elif self.step == YELLOW:
                self.step = CLEARANCE
                self.ends = at + self.timing.clearance
            elif self.step == CLEARANCE:
                if self.next_plan is not None:
                    self.plan = self.next_plan
                    self.next_plan = None
                    self.phase = 0
                else:
                    self.phase = (self.phase + 1) % len(self.plan)
                if self.walk_waiting:
                    self.walk_waiting = False
                    self.step = WALK
                    self.ends = at + self.timing.walk
                else:
                    self.step = GREEN
                    self.ends = at + self.timing.green
            else:
                self.step = GREEN
                self.ends = at + self.timing.green

    def light(self, approach, now):
        self._advance(now)
        going = self.step in (GREEN, YELLOW)
        return self.step if going and self.plan[self.phase].includes(approach) else "red"

    def snapshot(self, now):
        return " ".join(f"{a}={self.light(a, now)}" for a in APPROACHES)

    def walk_on(self, now):
        self._advance(now)
        return self.step == WALK

    def request_walk(self, now):
        self._advance(now)
        if self.walk_waiting:
            return False
        self.walk_waiting = True
        return True

    def change_plan(self, plan, now):
        self._advance(now)
        self.next_plan = plan
