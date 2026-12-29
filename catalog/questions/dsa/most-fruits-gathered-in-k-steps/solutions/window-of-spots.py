def max_total_fruits(fruits: list[list[int]], start_pos: int, k: int) -> int:
    best = 0
    total = 0
    left = 0
    for right in range(len(fruits)):
        right_pos, amount = fruits[right]
        total += amount
        while left <= right:
            left_pos = fruits[left][0]
            # The cheapest walk goes to the nearer end of the run first, then across to the other end.
            near, far = left_pos, right_pos
            if abs(start_pos - right_pos) < abs(start_pos - left_pos):
                near, far = right_pos, left_pos
            trip = abs(start_pos - near)
            gap = abs(far - near)
            cost = trip + gap
            if cost <= k:
                break
            # Too many steps: no longer run from this spot can fit either.
            total -= fruits[left][1]
            left += 1
        best = max(best, total)
    return best
