from collections import Counter


def fewest_balanced_pieces(s: str) -> int:
    n = len(s)
    # best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    best = [0] + [n] * n
    for end in range(1, n + 1):
        for start in range(end):
            # Count the letters of the last piece, s[start:end], from scratch.
            piece = s[start:end]
            counts = Counter(piece)
            least = min(counts.values())
            most = max(counts.values())
            if least == most:
                pieces = best[start] + 1
                best[end] = min(best[end], pieces)
    return best[n]
