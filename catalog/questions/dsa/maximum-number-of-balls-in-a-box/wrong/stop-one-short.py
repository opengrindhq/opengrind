def count_balls(low_limit: int, high_limit: int) -> int:
    # Wrong on purpose: the loop stops one short, so the top ball is never counted.
    boxes = [0] * 64
    for ball in range(low_limit, high_limit):
        total = 0
        number = ball
        while number:
            number, digit = divmod(number, 10)
            total += digit
        boxes[total] += 1
    return max(boxes)
