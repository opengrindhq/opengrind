# Generators for the random and large tests. Each takes the harness's seeded rng and returns the arguments
# by name. Every grid is built so that its open blocks form one connected group.

N = 100000


def small_random(rng):
    # Mask 1: only the top block open, 2: only the bottom, 3: both. Each column shares a row with the
    # column before it, so the open blocks stay in one group.
    n = rng.int(6, 12)
    masks = []
    prev = 0
    for _ in range(n):
        m = rng.int(1, 3)
        if prev and not (prev & m):
            m = 3
        masks.append(m)
        prev = m
    top = ''.join('.' if m & 1 else 'x' for m in masks)
    bottom = ''.join('.' if m & 2 else 'x' for m in masks)
    return {'top': top, 'bottom': bottom}


def random_connected(rng):
    n = N
    masks = []
    prev = 0
    for _ in range(n):
        m = rng.int(1, 3)
        if prev and not (prev & m):
            m = 3
        masks.append(m)
        prev = m
    top = ''.join('.' if m & 1 else 'x' for m in masks)
    bottom = ''.join('.' if m & 2 else 'x' for m in masks)
    return {'top': top, 'bottom': bottom}


def full_open(rng):
    return {'top': '.' * N, 'bottom': '.' * N}


def comb(rng):
    # Top row fully open. A bottom block is open only above columns 1, 4, 7, and so on, so each such top
    # block splits the row and cuts off its bottom block.
    return {'top': '.' * N, 'bottom': ''.join('.' if c % 3 == 1 else 'x' for c in range(N))}
