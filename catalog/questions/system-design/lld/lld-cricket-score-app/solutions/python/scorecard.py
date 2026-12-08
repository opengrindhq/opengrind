from dataclasses import dataclass


@dataclass
class BatterLine:
    runs: int = 0
    balls: int = 0
    out: bool = False


@dataclass
class BowlerLine:
    balls: int = 0
    runs: int = 0
    wickets: int = 0


class Scorecard:
    """Every total, built by applying deliveries one by one."""

    def __init__(self, rules):
        self.rules = rules
        self.runs = 0
        self.lost = 0
        self.extra_runs = 0
        self.legal_balls = 0
        self.in_over = 0
        self.open_bowler = ""
        self.last_bowler = ""
        self.batters = {}
        self.bowlers = {}

    @staticmethod
    def overs_text(balls):
        return f"{balls // 6}.{balls % 6}"

    def closed(self):
        limit = self.rules.ball_limit()
        return self.lost >= self.rules.wickets_to_close or (limit > 0 and self.legal_balls >= limit)

    def accepts(self, d):
        if not d.valid() or self.closed():
            return False
        if d.batter in self.bowlers or d.bowler in self.batters:
            return False
        batter = self.batters.get(d.batter)
        if batter is not None and batter.out:
            return False
        if self.open_bowler != "":
            return d.bowler == self.open_bowler
        return d.bowler != self.last_bowler

    def apply(self, d):
        batter = self.batters.setdefault(d.batter, BatterLine())
        bowler = self.bowlers.setdefault(d.bowler, BowlerLine())
        if self.open_bowler == "":
            self.open_bowler = d.bowler
        self.runs += d.team_runs()
        self.extra_runs += d.extra_runs()
        batter.runs += d.batter_runs()
        if d.faced():
            batter.balls += 1
        bowler.runs += d.bowler_runs()
        if d.is_dismissal():
            self.lost += 1
            batter.out = True
            if d.bowler_wicket():
                bowler.wickets += 1
        if d.legal():
            bowler.balls += 1
            self.legal_balls += 1
            self.in_over += 1
            if self.in_over == 6:
                self.in_over = 0
                self.last_bowler = self.open_bowler
                self.open_bowler = ""

    def total(self):
        return self.runs

    def overs(self):
        return Scorecard.overs_text(self.legal_balls)

    def state(self):
        return "closed" if self.closed() else "live"

    def extras(self):
        return self.extra_runs

    def wickets(self):
        return self.lost

    def batter_line(self, name):
        line = self.batters.get(name)
        return "0/0" if line is None else f"{line.runs}/{line.balls}"

    def bowler_line(self, name):
        line = self.bowlers.get(name)
        if line is None:
            return "0.0-0"
        return f"{Scorecard.overs_text(line.balls)}-{line.runs}"

    def bowler_wickets(self, name):
        line = self.bowlers.get(name)
        return 0 if line is None else line.wickets

    def is_out(self, name):
        line = self.batters.get(name)
        return line is not None and line.out

    def score(self):
        return f"{self.runs}/{self.lost}"
