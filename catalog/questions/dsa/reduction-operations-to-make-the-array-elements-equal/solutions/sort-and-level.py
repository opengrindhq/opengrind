def reduction_operations(nums: list[int]) -> int:
    # A number makes one move for each different value below it, and that count is its level.
    ordered = sorted(nums)
    level = 0
    moves = 0
    for i in range(1, len(ordered)):
        if ordered[i] != ordered[i - 1]:
            level += 1
        moves += level
    return moves
