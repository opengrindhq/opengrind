"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
NAMES = [chr(ord("a") + i) + chr(ord("a") + j) for i in range(26) for j in range(10)]


def random_network(rng):
    # About one pair in twenty-five is friends, and the question asks about people two to four steps away.
    friends = [[] for _ in range(N)]
    for a in range(N):
        for b in range(a + 1, N):
            if rng.int(1, 25) == 1:
                friends[a].append(b)
                friends[b].append(a)
    watched = [[NAMES[rng.int(0, len(NAMES) - 1)] for _ in range(rng.int(1, 12))] for _ in range(N)]
    return {"watched_videos": watched, "friends": friends, "id": rng.int(0, N - 1), "level": rng.int(2, 4)}


def deep_chain(rng):
    # Everyone is friends with the next person along a line of 100, so the far end is 99 steps from the start.
    friends = []
    for i in range(N):
        neighbours = []
        if i > 0:
            neighbours.append(i - 1)
        if i < N - 1:
            neighbours.append(i + 1)
        friends.append(neighbours)
    watched = [[NAMES[rng.int(0, len(NAMES) - 1)]] for _ in range(N)]
    return {"watched_videos": watched, "friends": friends, "id": 0, "level": N - 1}


def crowd(rng):
    # Everyone is friends with everyone else, and every person lists 100 videos, so the answer is long.
    friends = [[j for j in range(N) if j != i] for i in range(N)]
    watched = [[NAMES[rng.int(0, len(NAMES) - 1)] for _ in range(100)] for _ in range(N)]
    return {"watched_videos": watched, "friends": friends, "id": rng.int(0, N - 1), "level": 1}
