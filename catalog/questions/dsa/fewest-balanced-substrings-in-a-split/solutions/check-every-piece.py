from collections import Counter


def fewest_balanced_pieces(s: str) -> int:
    n = len(s)
    # best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    best = [0] + [n] * n
    for end in range(1, n + 1):
        for start in range(end):
            counts = Counter(s[start:end])
            if len(set(counts.values())) == 1:
                best[end] = min(best[end], best[start] + 1)
    return best[n]
