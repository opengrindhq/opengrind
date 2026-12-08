def take_characters(s: str, k: int) -> int:
    # Wrong on purpose: only a prefix, or only a suffix, is ever taken.
    best = -1
    for side in (s, s[::-1]):
        seen = {"a": 0, "b": 0, "c": 0}
        for i, ch in enumerate(side):
            seen[ch] += 1
            if all(seen[x] >= k for x in "abc"):
                if best == -1 or i + 1 < best:
                    best = i + 1
                break
    return best
