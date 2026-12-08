from itertools import product


def shortest_missing_sequence(rolls: list[int], k: int) -> int:
    # Try each length in turn, and every sequence of that length, until one cannot be taken.
    def takeable(seq):
        it = iter(rolls)
        return all(any(r == x for r in it) for x in seq)

    length = 1
    while True:
        for seq in product(range(1, k + 1), repeat=length):
            if not takeable(seq):
                return length
        length += 1
