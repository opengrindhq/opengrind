def fewest_balanced_pieces(s: str) -> int:
    n = len(s)
    # best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
    best = [0] + [n] * n
    for start in range(n):
        counts = [0] * 26
        distinct = 0
        most = 0
        for end in range(start, n):
            letter = ord(s[end]) - ord("a")
            if counts[letter] == 0:
                distinct += 1
            counts[letter] += 1
            most = max(most, counts[letter])
            # The piece is balanced when `distinct` letters each appear `most` times.
            if distinct * most == end - start + 1:
                best[end + 1] = min(best[end + 1], best[start] + 1)
    return best[n]
