def max_total_fruits(fruits: list[list[int]], start_pos: int, k: int) -> int:
    best = 0
    total = 0
    left = 0
    for right in range(len(fruits)):
        total += fruits[right][1]
        right_pos = fruits[right][0]
        # Covering the run from its left spot to its right spot costs the gap between them, plus the
        # shorter trip from the start to one of those two ends.
        while left <= right and (right_pos - fruits[left][0]) + min(
            abs(start_pos - fruits[left][0]), abs(start_pos - right_pos)
        ) > k:
            total -= fruits[left][1]
            left += 1
        best = max(best, total)
    return best
