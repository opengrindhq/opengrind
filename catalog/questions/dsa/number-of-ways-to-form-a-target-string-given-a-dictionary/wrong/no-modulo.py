from collections import Counter


def num_ways(words: list[str], target: str) -> int:
    # Wrong on purpose: the count is never reduced, so long targets return a huge number.
    m = len(target)
    ways = [0] * (m + 1)
    ways[0] = 1
    for column in zip(*words):
        counts = Counter(column)
        for i in range(m, 0, -1):
            ways[i] = ways[i] + ways[i - 1] * counts[target[i - 1]]
    return ways[m]
