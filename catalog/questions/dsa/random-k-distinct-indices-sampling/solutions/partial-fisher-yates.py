import random


def sample_indices(low: int, high: int) -> list[int]:
    k = random.randint(low, high)
    pool = list(range(12))
    for i in range(k):
        unused = 12 - i  # spots i to 11 hold the indices not used yet
        j = i + random.randrange(unused)
        pool[i], pool[j] = pool[j], pool[i]
    return pool[:k]
