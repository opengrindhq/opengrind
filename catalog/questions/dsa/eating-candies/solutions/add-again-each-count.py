def eat_candies(sizes: list[int]) -> list[int]:
    left_total, right_total = sizes[0], 0
    moves = 1
    last = sizes[0]  # what the previous move took
    lo, hi = 1, len(sizes) - 1  # the candies still in the row
    left_turn = False
    while lo <= hi:
        count = 0
        taken = 0
        while taken <= last and count < hi - lo + 1:
            count += 1
            taken = 0  # add this many candies from zero
            for k in range(count):
                i = lo + k if left_turn else hi - k
                taken += sizes[i]
        if left_turn:
            left_total += taken
            lo += count
        else:
            right_total += taken
            hi -= count
        moves += 1
        last = taken
        left_turn = not left_turn
    return [moves, left_total, right_total]
