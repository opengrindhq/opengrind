class Leaderboard:
    def __init__(self):
        self.totals = {}

    def add_score(self, player_id, score):
        self.totals[player_id] = self.totals.get(player_id, 0) + score

    def top(self, k):
        left = list(self.totals.values())
        total = 0
        for _ in range(k):
            best = 0
            for i in range(1, len(left)):
                if left[i] > left[best]:
                    best = i
            total += left[best]
            left[best] = -1  # used; every real total is at least 0
        return total

    def reset(self, player_id):
        self.totals[player_id] = 0
