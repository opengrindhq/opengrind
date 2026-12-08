class Leaderboard:
    def __init__(self):
        self.entries = []  # [player id, score] for each addScore call

    def add_score(self, player_id, score):
        self.entries.append([player_id, score])

    def top(self, k):
        scores = sorted((s for _, s in self.entries), reverse=True)
        return sum(scores[:k])

    def reset(self, player_id):
        self.entries = [e for e in self.entries if e[0] != player_id]
