from itertools import combinations


def get_length_of_optimal_compression(s: str, k: int) -> int:
    def encoded(t: str) -> int:
        length, i = 0, 0
        while i < len(t):
            j = i
            while j < len(t) and t[j] == t[i]:
                j += 1
            length += 1 if j - i == 1 else 1 + len(str(j - i))
            i = j
        return length

    best = encoded(s)
    for removed in range(1, min(k, len(s)) + 1):
        for drop in combinations(range(len(s)), removed):
            gone = set(drop)
            t = "".join(ch for idx, ch in enumerate(s) if idx not in gone)
            best = min(best, encoded(t))
    return best
