def total_money(n: int) -> int:
    # Wrong on purpose: the amount rises by 1 every day and never drops back when a week starts.
    return sum(range(1, n + 1))
