def find_rotate_steps(ring: str, key: str) -> int:
    # Wrong on purpose: each letter is spelled from the nearest copy, without looking at the letters after it.
    r = len(ring)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    def turn(a: int, b: int) -> int:
        d = abs(a - b)
        return min(d, r - d)

    at, total = 0, 0
    for ch in key:
        nearest = min(copies[ch], key=lambda q: turn(at, q))
        total += turn(at, nearest) + 1
        at = nearest
    return total
