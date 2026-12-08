# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def large_random(rng):
    # Letters drawn at random, so almost every window holds many kinds.
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'s': s, 'k': rng.int(1, 26)}


def large_runs(rng):
    # Runs of one letter, so exact windows with several kinds are long.
    parts = []
    total = 0
    while total < N:
        run = rng.int(1, 2000)
        parts.append(chr(97 + rng.int(0, 25)) * run)
        total += run
    s = ''.join(parts)[:N]
    return {'s': s, 'k': rng.int(2, 7)}


def large_no_answer(rng):
    # One letter repeated, with k at the largest allowed value: no substring has that many kinds.
    return {'s': 'q' * N, 'k': N}
