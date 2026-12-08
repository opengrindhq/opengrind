def max_total_fruits(fruits: list[list[int]], start_pos: int, k: int) -> int:
    # Wrong on purpose: a run is priced as walking to its left spot first, then across to the right one.
    best = 0
    total = 0
    left = 0
    for right in range(len(fruits)):
        total += fruits[right][1]
        while left <= right and (fruits[right][0] - fruits[left][0]) + abs(start_pos - fruits[left][0]) > k:
            total -= fruits[left][1]
            left += 1
        best = max(best, total)
    return best
