def count_balls(low_limit: int, high_limit: int) -> int:
    balls = high_limit - low_limit + 1
    placed = 0
    best = 0
    box = 0
    while placed < balls:
        box += 1
        inside = []
        for ball in range(low_limit, high_limit + 1):
            total = sum(int(digit) for digit in str(ball))
            if total == box:
                inside.append(ball)
        count = len(inside)
        placed += count
        best = max(best, count)
    return best
