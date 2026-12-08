"""The scale phase's large tests. Each takes the shared seeded `rng` and returns one test's calls and inputs."""


class _Story:
    def __init__(self):
        self.calls, self.inputs = ["Leaderboard"], [[]]

    def call(self, name, *args):
        self.calls.append(name)
        self.inputs.append(list(args))

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def _id(n):
    return f"p{n}"


def busy_evening(rng):
    """190,000 players join, then 150,000 calls: mostly rank lookups, some new scores, top and around, a few bans."""
    players, calls = 190_000, 150_000
    s = _Story()
    best = {}
    for n in range(players):
        score = rng.int(0, 1_000_000)
        best[n] = score
        s.call("submit", _id(n), score)
    banned = []
    for _ in range(calls):
        roll = rng.int(1, 100)
        n = rng.int(0, players - 1)
        if roll <= 10:
            # About half of these beat the player's best, the rest change nothing.
            score = best[n] + rng.int(-2_000, 2_000)
            best[n] = max(best[n], score)
            s.call("submit", _id(n), max(-1_000_000_000, min(1_000_000_000, score)))
        elif roll <= 90:
            s.call("rank", _id(n))
        elif roll <= 95:
            s.call("top", rng.int(1, 10))
        elif roll <= 99:
            s.call("around", _id(n), rng.int(0, 3))
        elif banned and rng.int(0, 1) == 0:
            s.call("unban", banned.pop(rng.int(0, len(banned) - 1)))
        else:
            banned.append(_id(n))
            s.call("ban", _id(n))
    return s.args()


def crowded_scores(rng):
    """150,000 players on only 50 different scores, so nearly every place is a tie, then 150,000 mixed calls."""
    players, calls = 150_000, 150_000
    s = _Story()
    best = {}
    for n in range(players):
        best[n] = rng.int(0, 49)
        s.call("submit", _id(n), best[n])
    for _ in range(calls):
        roll = rng.int(1, 100)
        n = rng.int(0, players - 1)
        if roll <= 8:
            # One point at a time: a player draws level with everyone a point above and goes behind them.
            best[n] += rng.int(0, 1)
            s.call("submit", _id(n), best[n])
        elif roll <= 88:
            s.call("rank", _id(n))
        elif roll <= 94:
            s.call("around", _id(n), rng.int(1, 2))
        elif roll <= 97:
            s.call("ban", _id(n))
        else:
            s.call("unban", _id(n))
    s.call("top", 10)
    return s.args()
