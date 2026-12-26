def jumping_numbers(n: int) -> list[int]:
    # Wrong on purpose: follows the children at once, so the list is not in increasing order.
    result = []

    def visit(x):
        result.append(x)
        if x == 0:
            return
        last = x % 10
        for d in (last - 1, last + 1):
            if 0 <= d <= 9 and x * 10 + d <= n:
                visit(x * 10 + d)

    for start in range(10):
        if start <= n:
            visit(start)
    return result
