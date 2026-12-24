class Leaderboard:
    def __init__(self):
        self.totals = {}  # player id -> total score

    def add_score(self, player_id, score):
        before = self.totals.get(player_id, 0)
        self.totals[player_id] = before + score

    def top(self, k):
        ranked = sorted(self.totals.values(), reverse=True)
        top_sum = sum(ranked[:k])
        return top_sum

    def reset(self, player_id):
        self.totals[player_id] = 0
