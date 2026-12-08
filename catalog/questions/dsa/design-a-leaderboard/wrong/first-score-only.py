class Leaderboard:
    def __init__(self):
        self.totals = {}

    def add_score(self, player_id, score):
        if player_id not in self.totals:
            self.totals[player_id] = score

    def top(self, k):
        return sum(sorted(self.totals.values(), reverse=True)[:k])

    def reset(self, player_id):
        self.totals[player_id] = 0
