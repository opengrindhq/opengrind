def insert_into_circle(circle, insert_val):
    # Wrong on purpose: assumes some gap always takes the new value, so equal values return the circle unchanged.
    n = len(circle)
    if n == 0:
        return [insert_val]
    for k in range(n):
        cur, nxt = circle[k], circle[(k + 1) % n]
        if cur <= insert_val <= nxt or (cur > nxt and (insert_val >= cur or insert_val <= nxt)):
            return circle[: k + 1] + [insert_val] + circle[k + 1 :]
    return circle
