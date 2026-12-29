def count_balls(low_limit: int, high_limit: int) -> int:
    highest_box = 9 * len(str(high_limit))
    boxes = [0] * (highest_box + 1)
    best = 0
    for ball in range(low_limit, high_limit + 1):
        total = 0
        number = ball
        while number:
            number, digit = divmod(number, 10)
            total += digit
        boxes[total] += 1
        best = max(best, boxes[total])
    return best
