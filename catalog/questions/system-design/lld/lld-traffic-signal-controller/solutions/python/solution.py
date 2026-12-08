from junction import Junction
from machine import Machine
from models import Timing


class SignalController:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, green, yellow, clearance):
        self.junction = Junction()
        self.machine = Machine(Timing(green, yellow, clearance), self.junction.default_plan())

    def light(self, approach, now):
        return self.machine.light(approach, now) if self.junction.knows(approach) else ""

    def snapshot(self, now):
        return self.machine.snapshot(now)

    def press_walk(self, now):
        return self.machine.request_walk(now)

    def walk_signal(self, now):
        return "walk" if self.machine.walk_on(now) else "wait"

    def set_plan(self, plan, now):
        phases = self.junction.build_plan(plan)
        if phases is None:
            return False
        self.machine.change_plan(phases, now)
        return True
