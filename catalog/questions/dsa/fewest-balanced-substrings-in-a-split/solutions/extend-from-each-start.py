def fewest_balanced_pieces(s: str) -> int:
    n = len(s)
    # best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    best = [0] + [n] * n
    for start in range(n):
        counts = [0] * 26
        distinct = 0
        most = 0
        # The piece is s[start:end]. Each pass adds one letter to it.
        for end in range(start + 1, n + 1):
            letter = ord(s[end - 1]) - ord("a")
            if counts[letter] == 0:
                distinct += 1
            counts[letter] += 1
            most = max(most, counts[letter])
            length = end - start
            # The piece is balanced when all `distinct` letters appear `most` times.
            full = distinct * most
            if full == length:
                pieces = best[start] + 1
                best[end] = min(best[end], pieces)
    return best[n]
