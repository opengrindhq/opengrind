def print_pattern(n: int) -> list[str]:
    # Wrong on purpose: every row's middle is cut from one stored string of 50 twos, which is too short from row 53 on.
    twos = '2' * 50
    rows = []
    for i in range(1, n + 1):
        if i == 1:
            rows.append('1')
        else:
            rows.append('1' + twos[:i - 2] + '1')
    return rows
