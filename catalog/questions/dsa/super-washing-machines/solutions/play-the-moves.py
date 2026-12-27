def find_min_moves(machines: list[int]) -> int:
    n = len(machines)
    total = sum(machines)
    if total % n:
        return -1
    share = total // n

    # What each machine has to pass to its left and to its right.
    to_left = [0] * n
    to_right = [0] * n
    have = 0
    for gap in range(n - 1):
        have += machines[gap]  # held by all the machines left of this gap
        want = share * (gap + 1)  # what those machines must end with
        cross = abs(have - want)
        if have > want:
            to_right[gap] = cross
        else:
            to_left[gap + 1] = cross

    held = machines[:]
    to_pass = [to_left[i] + to_right[i] for i in range(n)]
    busiest = max(to_pass)
    moves = 0
    while busiest > 0:
        # Chosen before anything moves: a dress that arrives now can't be passed on until the next move.
        givers = [i for i in range(n) if to_pass[i] > 0 and held[i] > 0]
        for i in givers:
            held[i] -= 1
            to_pass[i] -= 1
            if to_right[i] > 0:
                to_right[i] -= 1
                held[i + 1] += 1
            else:
                to_left[i] -= 1
                held[i - 1] += 1
        busiest = max(to_pass)
        moves += 1
    return moves
