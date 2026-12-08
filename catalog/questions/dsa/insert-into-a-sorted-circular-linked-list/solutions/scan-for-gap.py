def insert_into_circle(circle, insert_val):
    n = len(circle)
    if n == 0:
        return [insert_val]
    for k in range(n):
        cur, nxt = circle[k], circle[(k + 1) % n]
        # Fits between two neighbours, or sits at the drop from the largest value back to the smallest.
        fits = cur <= insert_val <= nxt
        at_drop = cur > nxt and (insert_val >= cur or insert_val <= nxt)
        if fits or at_drop:
            return circle[: k + 1] + [insert_val] + circle[k + 1 :]
    # No drop at all means every value is equal, so any spot works.
    return circle[:1] + [insert_val] + circle[1:]
