"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _board(rng, count, ops):
    # `count` players join first, then a mix of addScore, top and reset on the players already present.
    # K never exceeds the number of players, and players are never removed.
    ids = rng.sample(range(1, 10001), count)
    calls = ["Leaderboard"]
    inputs = [[]]
    for pid in ids:
        calls.append("add_score")
        inputs.append([pid, rng.int(1, 100)])
    for _ in range(ops):
        kind = rng.int(0, 2)
        if kind == 0:
            calls.append("add_score")
            inputs.append([ids[rng.int(0, count - 1)], rng.int(1, 100)])
        elif kind == 1:
            calls.append("top")
            inputs.append([rng.int(1, count)])
        else:
            calls.append("reset")
            inputs.append([ids[rng.int(0, count - 1)]])
    return {"calls": calls, "inputs": inputs}


def random_board_small(rng):
    return _board(rng, 20, 200)


def random_board_full(rng):
    return _board(rng, 300, 690)


def many_players(rng):
    # 450 players, then 550 top calls, each asking for at least half of the players.
    count = 450
    ids = rng.sample(range(1, 10001), count)
    calls = ["Leaderboard"] + ["add_score"] * count + ["top"] * 550
    inputs = [[]] + [[pid, rng.int(1, 100)] for pid in ids] + [[rng.int(count // 2, count)] for _ in range(550)]
    return {"calls": calls, "inputs": inputs}
