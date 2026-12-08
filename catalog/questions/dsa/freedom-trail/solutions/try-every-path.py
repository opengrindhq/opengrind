def find_rotate_steps(ring: str, key: str) -> int:
    r = len(ring)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    def turn(a: int, b: int) -> int:
        d = abs(a - b)
        return min(d, r - d)

    def spell(i: int, at: int) -> int:
        if i == len(key):
            return 0
        return min(turn(at, p) + 1 + spell(i + 1, p) for p in copies[key[i]])

    return spell(0, 0)
