def count_committees(men: int, women: int) -> int:
    # Wrong on purpose: removes the all-men committees but forgets the all-women ones.
    def choose3(n: int) -> int:
        return n * (n - 1) * (n - 2) // 6

    return choose3(men + women) - choose3(men)
