def final_x(start: int, props: list[list[int]]) -> int:
    x = start
    y = max((max(y1, y2) for _, y1, _, y2 in props), default=0) + 1  # above every prop
    while y > 0:
        floor = y - 1
        best = -1  # the highest prop met between floor and y; its height at x is best_num / best_den
        best_num, best_den = 0, 1
        for i in range(len(props)):
            x1, y1, x2, y2 = props[i]
            if x < x1 or x > x2:
                continue
            den = x2 - x1
            num = y1 * den + (y2 - y1) * (x - x1)
            if num >= y * den or num < floor * den:
                continue  # not met during this one-unit drop
            if best < 0 or num * best_den > best_num * den:
                best, best_num, best_den = i, num, den
        if best < 0:
            y = floor
            continue
        x1, y1, x2, y2 = props[best]
        if y1 <= y2:
            x, y = x1, y1
        else:
            x, y = x2, y2
    return x
