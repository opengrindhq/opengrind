def print_pattern(n: int) -> list[str]:
    # Wrong on purpose: one fixed buffer of 50 twos is sliced for every row's middle.
    twos = '2' * 50
    rows = []
    for i in range(1, n + 1):
        if i == 1:
            rows.append('1')
        else:
            rows.append('1' + twos[:i - 2] + '1')
    return rows
