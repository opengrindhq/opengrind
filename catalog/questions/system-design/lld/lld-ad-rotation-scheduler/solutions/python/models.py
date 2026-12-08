from dataclasses import dataclass


@dataclass
class Window:
    start: int
    end: int

    def contains(self, now):
        return self.start <= now < self.end


@dataclass
class Campaign:
    name: str
    quota: int
    weight: int
    shown: int = 0
    window: Window = None

    def can_show(self, now):
        return self.shown < self.quota and (self.window is None or self.window.contains(now))

    def show(self):
        self.shown += 1
