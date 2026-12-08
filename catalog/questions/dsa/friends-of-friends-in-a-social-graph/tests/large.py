N = 100_000


def random_graph(rng):
    n = N
    seen = set()
    left = []
    right = []
    while len(left) < 100_000:
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        if a == b:
            continue
        key = (a, b) if a < b else (b, a)
        if key in seen:
            continue
        seen.add(key)
        left.append(a)
        right.append(b)
    return {"users": n, "left": left, "right": right, "source": rng.int(0, n - 1)}


def long_path(rng):
    # One chain of users; the source sits in the middle so both directions matter.
    return {"users": N, "left": list(range(N - 1)), "right": list(range(1, N)), "source": 50_000}


def star_big(rng):
    # User 0 is friends with everyone else, so the answer is almost every user.
    return {"users": N, "left": [0] * (N - 1), "right": list(range(1, N)), "source": rng.int(1, N - 1)}
