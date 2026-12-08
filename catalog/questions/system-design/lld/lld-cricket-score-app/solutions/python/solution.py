from delivery import Delivery
from innings import Innings
from rules import Rules


class CricketScorer:
    """The class the tests call. It only passes calls along and turns a refusal into false."""

    def __init__(self, max_overs):
        self.innings = Innings(Rules(max_overs))

    def ball(self, batter, bowler, runs):
        return self.innings.record(Delivery("run", batter, bowler, runs))

    def extra(self, kind, batter, bowler, runs):
        d = Delivery(kind, batter, bowler, runs)
        return d.is_extra() and self.innings.record(d)

    def wicket(self, batter, bowler, how, runs):
        d = Delivery(how, batter, bowler, runs)
        return d.is_dismissal() and self.innings.record(d)

    def correct(self, number, kind, batter, bowler, runs):
        return self.innings.correct(number, Delivery(kind, batter, bowler, runs))

    def undo(self):
        return self.innings.undo()

    def entries(self):
        return self.innings.entries()

    def total(self):
        return self.innings.card.total()

    def overs(self):
        return self.innings.card.overs()

    def state(self):
        return self.innings.card.state()

    def extras(self):
        return self.innings.card.extras()

    def batter_line(self, name):
        return self.innings.card.batter_line(name)

    def bowler_line(self, name):
        return self.innings.card.bowler_line(name)

    def wickets(self):
        return self.innings.card.wickets()

    def bowler_wickets(self, name):
        return self.innings.card.bowler_wickets(name)

    def is_out(self, name):
        return self.innings.card.is_out(name)

    def score(self):
        return self.innings.card.score()
