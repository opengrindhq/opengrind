def final_x(start: int, props: list[list[int]]) -> int:
    x = start
    top = max((max(y1, y2) for _, y1, _, y2 in props), default=0) + 1  # above every prop
    while True:
        best = -1  # the highest prop under the object; its height at x is best_num / best_den
        best_num, best_den = 0, 1
        for i in range(len(props)):
            x1, y1, x2, y2 = props[i]
            if x < x1 or x > x2:
                continue
            den = x2 - x1
            num = y1 * den + (y2 - y1) * (x - x1)
            if num >= top * den:
                continue  # at or above the object
            if best < 0 or num * best_den > best_num * den:
                best, best_num, best_den = i, num, den
        if best < 0:
            return x
        x1, y1, x2, y2 = props[best]
        if y1 <= y2:
            x, top = x1, y1
        else:
            x, top = x2, y2
