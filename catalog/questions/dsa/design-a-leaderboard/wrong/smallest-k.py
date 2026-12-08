class Leaderboard:
    def __init__(self):
        self.totals = {}

    def add_score(self, player_id, score):
        self.totals[player_id] = self.totals.get(player_id, 0) + score

    def top(self, k):
        return sum(sorted(self.totals.values())[:k])

    def reset(self, player_id):
        self.totals[player_id] = 0
