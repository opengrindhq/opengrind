def min_total_moves(height: int, width: int, squirrel: list[int], tree: list[int], nuts: list[list[int]]) -> int:
    total = 0
    best = None
    for i in range(len(nuts)):
        nut = nuts[i]
        to_tree = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1])
        round_trip = 2 * to_tree
        total += round_trip
        # Going first swaps the trip out from the tree for the walk from the squirrel.
        walk = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1])
        change = walk - to_tree
        if best is None or change < best:
            best = change
    return total + best
