def is_good_array(nums: list[int]) -> bool:
    reached = [0]
    seen = {0}
    for total in reached:  # the list grows while we walk it
        if total == 1:
            return True
        # Above 0, take one number away. Otherwise add one.
        moves = [total - x if total > 0 else total + x for x in nums]
        for nxt in moves:
            if nxt not in seen:
                seen.add(nxt)
                reached.append(nxt)
    return False
