def find_rotate_steps(ring: str, key: str) -> int:
    # Wrong on purpose: the dial only ever turns clockwise, so every move counts the steps going forward.
    r = len(ring)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    cost = [0] * r
    for ch in reversed(key):
        cost = [min((q - p) % r + 1 + cost[q] for q in copies[ch]) for p in range(r)]
    return cost[0]
