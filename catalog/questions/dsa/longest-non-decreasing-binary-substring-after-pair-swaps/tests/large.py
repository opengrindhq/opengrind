N = 200000


def random_row(rng):
    return {'s': ''.join('1' if rng.int(0, 1) else '0' for _ in range(N))}


def all_ones(rng):
    return {'s': '1' * N}


def blocks_row(rng):
    parts = []
    total = 0
    bit = '0'
    while total < N:
        k = min(rng.int(1, 5000), N - total)
        parts.append(bit * k)
        total += k
        bit = '1' if bit == '0' else '0'
    return {'s': ''.join(parts)}
