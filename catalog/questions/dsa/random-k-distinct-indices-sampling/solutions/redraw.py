import random


def sample_indices(low: int, high: int) -> list[int]:
    k = random.randint(low, high)
    taken = [False] * 12
    picked = []
    while len(picked) < k:
        index = random.randint(0, 11)
        if not taken[index]:
            taken[index] = True
            picked.append(index)
    return picked
