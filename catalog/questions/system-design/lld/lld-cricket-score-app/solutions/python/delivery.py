from dataclasses import dataclass

EXTRAS = ("wide", "noball", "bye", "legbye")
DISMISSALS = ("bowled", "caught", "lbw", "stumped", "runout")
KINDS = ("run",) + EXTRAS + DISMISSALS


@dataclass(frozen=True)
class Delivery:
    """One delivery as the scorer saw it, and who gets which runs from it."""
    kind: str
    batter: str
    bowler: str
    runs: int

    def valid(self):
        return (self.kind in KINDS and self.batter != "" and self.bowler != ""
                and self.batter != self.bowler and 0 <= self.runs <= 6)

    def is_extra(self):
        return self.kind in EXTRAS

    def is_dismissal(self):
        return self.kind in DISMISSALS

    def legal(self):
        return self.kind not in ("wide", "noball")

    def faced(self):
        return self.kind != "wide"

    def team_runs(self):
        return self.runs + 1 if self.kind in ("wide", "noball") else self.runs

    def extra_runs(self):
        if self.kind == "wide":
            return self.runs + 1
        if self.kind == "noball":
            return 1
        if self.kind in ("bye", "legbye"):
            return self.runs
        return 0

    def batter_runs(self):
        return 0 if self.kind in ("wide", "bye", "legbye") else self.runs

    def bowler_runs(self):
        return 0 if self.kind in ("bye", "legbye") else self.team_runs()

    def bowler_wicket(self):
        return self.is_dismissal() and self.kind != "runout"

    def line(self, number):
        return f"{number} {self.kind} {self.batter} {self.bowler} {self.runs}"
