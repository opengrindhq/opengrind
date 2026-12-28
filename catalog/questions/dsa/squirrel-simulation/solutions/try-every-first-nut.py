def min_total_moves(height: int, width: int, squirrel: list[int], tree: list[int], nuts: list[list[int]]) -> int:
    best = None
    for first in range(len(nuts)):
        moves = []  # the moves spent on each nut when nuts[first] is collected first
        for other in nuts:
            to_tree = abs(other[0] - tree[0]) + abs(other[1] - tree[1])
            moves.append(2 * to_tree)
        nut = nuts[first]
        walk = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1])
        carry = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1])
        moves[first] = walk + carry
        total = sum(moves)
        if best is None or total < best:
            best = total
    return best
