def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    n = max_choosable_integer
    if desired_total <= 0:
        return True
    if n * (n + 1) // 2 < desired_total:
        return False

    def wins(taken: frozenset, total: int) -> bool:
        for pick in range(1, n + 1):
            if pick in taken:
                continue
            if total + pick >= desired_total or not wins(taken | {pick}, total + pick):
                return True
        return False

    return wins(frozenset(), 0)
