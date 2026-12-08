# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
ALPHA = "abcdefghijklmnopqrstuvwxyz"
N = 100000


def random_row(rng):
    letters = list(ALPHA)
    rng.shuffle(letters)
    message = "".join(ALPHA[rng.int(0, 25)] for _ in range(N))
    return {"keyboard": "".join(letters), "message": message}


def wide_alternating(rng):
    # Reversed keyboard: a sits at 25 and z at 0, so every step costs 25.
    return {"keyboard": ALPHA[::-1], "message": "az" * (N // 2)}


def all_q_row(rng):
    return {"keyboard": ALPHA, "message": "q" * N}
