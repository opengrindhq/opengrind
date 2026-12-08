def find_rotate_steps(ring: str, key: str) -> int:
    r = len(ring)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    def turn(a: int, b: int) -> int:
        d = abs(a - b)
        return min(d, r - d)

    # cost[p]: fewest steps to spell the rest of the word when dial position p is under the pointer.
    cost = [0] * r
    for ch in reversed(key):
        cost = [min(turn(p, q) + 1 + cost[q] for q in copies[ch]) for p in range(r)]
    return cost[0]
