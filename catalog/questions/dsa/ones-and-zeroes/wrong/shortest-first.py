def find_max_form(strs: list[str], m: int, n: int) -> int:
    # Wrong on purpose: takes the shortest strings first, as long as both budgets allow.
    count = 0
    for s in sorted(strs, key=len):
        zeros = s.count("0")
        ones = len(s) - zeros
        if zeros <= m and ones <= n:
            m -= zeros
            n -= ones
            count += 1
    return count
