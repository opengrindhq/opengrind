import random


def sample_indices(low: int, high: int) -> list[int]:
    k = random.randint(low, high)
    pool = list(range(12))
    for i in range(k):
        j = random.randint(i, 11)
        pool[i], pool[j] = pool[j], pool[i]
    return pool[:k]
