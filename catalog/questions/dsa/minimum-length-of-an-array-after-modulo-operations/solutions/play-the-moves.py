def min_final_length(nums: list[int]) -> int:
    # Largest first, so the least value is always at the end.
    ordered = sorted(nums, reverse=True)
    values = ordered[:]
    stuck = []
    while len(values) > 1:
        least = values.pop()
        # Look for a value the least one doesn't divide. If there is none, this picks the largest value.
        remains = [value % least for value in values]
        pick = remains.index(max(remains))
        other = values.pop(pick)
        # Dividing a multiple by the least value gives zero, so divide the other way round.
        top, bottom = (other, least) if other % least else (least, other)
        rest = top % bottom
        if rest:
            values.append(rest)
        else:
            stuck.append(rest)
    return len(values) + len(stuck)
