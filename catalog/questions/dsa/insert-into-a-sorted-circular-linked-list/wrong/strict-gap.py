def insert_into_circle(circle, insert_val):
    # Wrong on purpose: a gap counts only when the new value is strictly between its neighbours.
    n = len(circle)
    if n == 0:
        return [insert_val]
    for k in range(n):
        cur, nxt = circle[k], circle[(k + 1) % n]
        if cur < insert_val < nxt or (cur > nxt and (insert_val > cur or insert_val < nxt)):
            return circle[: k + 1] + [insert_val] + circle[k + 1 :]
    return circle + [insert_val]
