class Leaderboard:
    def __init__(self):
        self.totals = {}  # player id -> total score

    def add_score(self, player_id, score):
        before = self.totals.get(player_id, 0)
        self.totals[player_id] = before + score

    def top(self, k):
        left = list(self.totals.values())  # a copy, so the real totals stay as they are
        top_sum = 0
        for pick in range(k):
            best = 0
            for i in range(1, len(left)):
                if left[i] > left[best]:
                    best = i
            picked = left[best]
            top_sum += picked
            left[best] = -1  # used; every real total is at least 0
        return top_sum

    def reset(self, player_id):
        self.totals[player_id] = 0
