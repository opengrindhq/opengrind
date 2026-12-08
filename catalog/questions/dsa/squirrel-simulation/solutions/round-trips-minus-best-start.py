def min_total_moves(height: int, width: int, squirrel: list[int], tree: list[int], nuts: list[list[int]]) -> int:
    total = 0
    best_change = None
    for nut in nuts:
        to_tree = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1])
        total += 2 * to_tree
        change = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1]) - to_tree
        if best_change is None or change < best_change:
            best_change = change
    return total + best_change
