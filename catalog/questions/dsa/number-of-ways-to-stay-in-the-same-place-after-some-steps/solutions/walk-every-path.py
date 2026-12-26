MOD = 10**9 + 7


def num_ways(steps, arr_len):
    def walk(pos, left):
        # How many walks from cell pos, with left steps still to make, end on cell 0.
        if left == 0:
            return 1 if pos == 0 else 0
        move = "stay"
        stayed = walk(pos, left - 1)
        went_left = 0
        if pos > 0:
            move = "left"
            went_left = walk(pos - 1, left - 1)
        went_right = 0
        if pos + 1 < arr_len:
            move = "right"
            went_right = walk(pos + 1, left - 1)
        ways = (stayed + went_left + went_right) % MOD
        return ways

    answer = walk(0, steps)
    return answer
