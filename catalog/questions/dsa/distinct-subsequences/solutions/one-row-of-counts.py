def num_distinct(s: str, t: str) -> int:
    # ways[j] counts the ways to spell t[:j] from the letters of s read so far.
    ways = [1] + [0] * len(t)
    for ch in s:
        for j in range(len(t), 0, -1):
            if ch == t[j - 1]:
                ways[j] += ways[j - 1]
    return ways[len(t)]
