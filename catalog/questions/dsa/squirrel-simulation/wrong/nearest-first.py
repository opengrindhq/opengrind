def min_total_moves(height: int, width: int, squirrel: list[int], tree: list[int], nuts: list[list[int]]) -> int:
    # Wrong on purpose: the squirrel collects the nut nearest to it first.
    total = 0
    for nut in nuts:
        total += 2 * (abs(nut[0] - tree[0]) + abs(nut[1] - tree[1]))
    nearest = min(nuts, key=lambda nut: abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1]))
    to_tree = abs(nearest[0] - tree[0]) + abs(nearest[1] - tree[1])
    walk = abs(nearest[0] - squirrel[0]) + abs(nearest[1] - squirrel[1])
    return total + walk - to_tree
