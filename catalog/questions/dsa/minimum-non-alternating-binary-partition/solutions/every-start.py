def min_pieces(s: str, frame: int) -> int:
    n = len(s)
    INF = float("inf")
    best = [0] + [INF] * n  # best[i]: the fewest pieces that cover the first i characters
    for i in range(1, n + 1):
        last = i - 1  # the piece's last character
        earliest = max(0, i - frame)  # any earlier start makes the piece too long
        latest = -1  # the latest start that puts an equal pair in the piece
        source = -1  # the start that needs the fewest pieces before it
        for start in range(last, earliest - 1, -1):
            if latest < 0 and start < last and s[start] == s[start + 1]:
                latest = start
            if latest >= 0 and best[start] + 1 < best[i]:
                best[i] = best[start] + 1
                source = start
    return -1 if best[n] == INF else best[n]
