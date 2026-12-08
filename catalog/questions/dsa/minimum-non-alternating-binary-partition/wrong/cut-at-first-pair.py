def min_pieces(s: str, frame: int) -> int:
    # Wrong on purpose: close each piece as soon as its first repeated neighbour appears.
    n = len(s)
    parts = 0
    start = 0
    while start < n:
        end = min(n, start + frame)
        cut = end
        for i in range(start + 1, end):
            if s[i] == s[i - 1]:
                cut = i + 1
                break
        parts += 1
        start = cut
    return parts
