def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    n = max_choosable_integer
    if desired_total <= 0:
        return True
    if n * (n + 1) // 2 < desired_total:
        return False
    seen = {}

    def wins(used: int, total: int) -> bool:
        if used in seen:
            return seen[used]
        result = False
        for pick in range(1, n + 1):
            bit = 1 << pick
            if used & bit:
                continue
            # The total is fixed by the picks, so the set of picks alone is the key.
            if total + pick >= desired_total or not wins(used | bit, total + pick):
                result = True
                break
        seen[used] = result
        return result

    return wins(0, 0)
