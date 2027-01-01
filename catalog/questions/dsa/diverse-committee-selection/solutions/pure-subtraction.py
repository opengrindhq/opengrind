def count_committees(men: int, women: int) -> int:
    def choose3(n: int) -> int:
        # Picks in order, divided by the 6 orders each trio comes up in.
        return n * (n - 1) * (n - 2) // 6

    total = choose3(men + women)
    all_men = choose3(men)
    all_women = choose3(women)
    mixed = total - all_men - all_women
    return mixed
