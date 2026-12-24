def find_max_form(strs: list[str], m: int, n: int) -> int:
    # Wrong on purpose: the budgets are walked upward, so one string can be counted again and again.
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for s in strs:
        zeros = s.count("0")
        ones = len(s) - zeros
        for z in range(zeros, m + 1):
            left_zeros = z - zeros
            for o in range(ones, n + 1):
                left_ones = o - ones
                leave = best[z][o]
                rest = best[left_zeros][left_ones]
                take = rest + 1
                if take > leave:
                    best[z][o] = take
    return best[m][n]
