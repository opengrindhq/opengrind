def find_max_form(strs: list[str], m: int, n: int) -> int:
    # Wrong on purpose: the budgets are walked upward, so one string can be counted again and again.
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for s in strs:
        zeros = s.count("0")
        ones = len(s) - zeros
        for z in range(zeros, m + 1):
            for o in range(ones, n + 1):
                best[z][o] = max(best[z][o], best[z - zeros][o - ones] + 1)
    return best[m][n]
