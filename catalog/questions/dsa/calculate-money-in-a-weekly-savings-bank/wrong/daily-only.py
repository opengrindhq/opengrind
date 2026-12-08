def total_money(n: int) -> int:
    # Wrong on purpose: the amount rises by one every day and never steps up at the start of a week.
    return sum(range(1, n + 1))
