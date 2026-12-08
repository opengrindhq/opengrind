class Leaderboard:
    def __init__(self):
        self.totals = {}  # player id -> total score

    def add_score(self, player_id, score):
        self.totals[player_id] = self.totals.get(player_id, 0) + score

    def top(self, k):
        return sum(sorted(self.totals.values(), reverse=True)[:k])

    def reset(self, player_id):
        self.totals[player_id] = 0
