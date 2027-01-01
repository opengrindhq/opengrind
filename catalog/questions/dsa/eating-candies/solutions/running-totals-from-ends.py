def eat_candies(sizes: list[int]) -> list[int]:
    left_total, right_total = sizes[0], 0
    moves = 1
    last = sizes[0]  # what the previous move took
    lo, hi = 1, len(sizes) - 1  # the candies still in the row
    left_turn = False
    while lo <= hi:
        taken = 0
        while lo <= hi and taken <= last:
            if left_turn:
                candy = sizes[lo]
                lo += 1
            else:
                candy = sizes[hi]
                hi -= 1
            taken += candy
        if left_turn:
            left_total += taken
        else:
            right_total += taken
        moves += 1
        last = taken
        left_turn = not left_turn
    return [moves, left_total, right_total]
