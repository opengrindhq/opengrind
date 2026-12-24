def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    n = max_choosable_integer
    if desired_total <= 0:
        return True
    # Even the whole pool falls short, so nobody ever reaches the target.
    if n * (n + 1) // 2 < desired_total:
        return False
    seen = {}

    def wins(used: int, total: int) -> bool:
        # The total is fixed by the picks, so the set of picks alone is the key.
        if used in seen:
            return seen[used]
        for pick in range(1, n + 1):
            bit = 1 << pick
            if used & bit:
                continue
            after = total + pick
            reply_wins = after < desired_total and wins(used | bit, after)
            if not reply_wins:
                result = True
                break
        else:
            # Every pick lets the other player win.
            result = False
        seen[used] = result
        return result

    return wins(0, 0)
