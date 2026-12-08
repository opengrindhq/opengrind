N = 100_000


# Random gate spots and crowds; the crowds total at most N.
def random_case(rng):
    return {"n": N, "gates": [rng.int(1, N) for _ in range(3)], "fishermen": [rng.int(0, 33333) for _ in range(3)]}


# Every spot is taken by someone: the crowds exactly fill the row.
def full_case(rng):
    return {"n": N, "gates": [1, 50000, 100000], "fishermen": [33333, 33333, 33334]}


# One huge crowd at spot 1, far from the other gates.
def far_gate_case(rng):
    return {"n": N, "gates": [100000, 1, 50000], "fishermen": [0, 99999, 1]}
