from collections import Counter


def num_ways(words: list[str], target: str) -> int:
    mod = 10**9 + 7
    m = len(target)
    # ways[i]: how many ways there are to spell target[:i] using the columns seen so far.
    ways = [0] * (m + 1)
    ways[0] = 1
    for k in range(len(words[0])):
        # How many words hold each letter in this column.
        counts = Counter(word[k] for word in words)
        # Longest prefix first, so ways[i - 1] still has the count from before this column.
        for i in range(m, 0, -1):
            ways[i] = (ways[i] + ways[i - 1] * counts[target[i - 1]]) % mod
    return ways[m]
