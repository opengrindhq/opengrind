def eat_candies(sizes: list[int]) -> list[int]:
    # Wrong on purpose: the move stops on a tie, when it needs a strictly larger total.
    n = len(sizes)
    left_total = sizes[0]
    right_total = 0
    moves = 1
    lo, hi = 1, n - 1
    prev = left_total
    left_turn = False
    while lo <= hi:
        s = 0
        if left_turn:
            while lo <= hi and s < prev:
                s += sizes[lo]
                lo += 1
            left_total += s
        else:
            while lo <= hi and s < prev:
                s += sizes[hi]
                hi -= 1
            right_total += s
        moves += 1
        prev = s
        left_turn = not left_turn
    return [moves, left_total, right_total]
