def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    n = max_choosable_integer
    if desired_total <= 0:
        return True
    # Even the whole pool falls short, so nobody ever reaches the target.
    if n * (n + 1) // 2 < desired_total:
        return False

    def wins(taken: frozenset, total: int) -> bool:
        # Can the player to move force a win from here?
        for pick in range(1, n + 1):
            if pick in taken:
                continue
            after = total + pick
            reply_wins = after < desired_total and wins(taken | {pick}, after)
            if not reply_wins:
                result = True
                break
        else:
            # Every pick lets the other player win.
            result = False
        return result

    return wins(frozenset(), 0)
