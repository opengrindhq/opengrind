def find_max_form(strs: list[str], m: int, n: int) -> int:
    best = 0

    def search(i, zeros_left, ones_left, count):
        nonlocal best
        if i == len(strs):
            best = max(best, count)
            return
        # Leave this string out, or take it when it still fits both budgets.
        search(i + 1, zeros_left, ones_left, count)
        s = strs[i]
        zeros = s.count("0")
        ones = len(s) - zeros
        if zeros <= zeros_left and ones <= ones_left:
            search(i + 1, zeros_left - zeros, ones_left - ones, count + 1)

    search(0, m, n, 0)
    return best
