from collections import Counter


def num_ways(words: list[str], target: str) -> int:
    # Wrong on purpose: the prefixes are updated shortest first, so one column can give two letters in a row.
    mod = 10**9 + 7
    m = len(target)
    ways = [0] * (m + 1)
    ways[0] = 1
    for column in zip(*words):
        counts = Counter(column)
        for i in range(1, m + 1):
            ways[i] = (ways[i] + ways[i - 1] * counts[target[i - 1]]) % mod
    return ways[m]
