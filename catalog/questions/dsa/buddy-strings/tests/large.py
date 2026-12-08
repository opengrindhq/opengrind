"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _random_letters(rng, n):
    return [LETTERS[rng.int(0, 25)] for _ in range(n)]


def one_swap_large(rng):
    # Two random positions swapped: the answer is true.
    s = _random_letters(rng, N)
    i, j = rng.sample(list(range(N)), 2)
    goal = s[:]
    goal[i], goal[j] = goal[j], goal[i]
    return {"s": "".join(s), "goal": "".join(goal)}


def three_changes_large(rng):
    # Three positions get a different letter: no single swap can fix three differences.
    s = _random_letters(rng, N)
    goal = s[:]
    for i in rng.sample(list(range(N)), 3):
        goal[i] = LETTERS[(LETTERS.index(s[i]) + 1 + rng.int(0, 24)) % 26]
    return {"s": "".join(s), "goal": "".join(goal)}


def all_same_large(rng):
    # One letter repeated at the limit: any swap leaves it unchanged, which is the goal.
    text = "m" * N
    return {"s": text, "goal": text}
