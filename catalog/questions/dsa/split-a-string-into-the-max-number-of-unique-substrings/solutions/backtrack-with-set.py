def max_unique_split(s: str) -> int:
    best = 0
    seen = set()

    def extend(start, pieces):
        nonlocal best
        left = len(s) - start  # letters still to cut
        if left == 0:
            best = max(best, pieces)
            return
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece in seen:
                continue
            seen.add(piece)
            extend(end, pieces + 1)
            seen.remove(piece)

    extend(0, 0)
    return best
