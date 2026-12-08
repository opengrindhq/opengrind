def rising_totals(heights: list[int]) -> list[int]:
    # totals[i]: the largest sum of a row that never drops up to position i, with each tower under its limit.
    totals = []
    stack = []  # (height, towers covered), tallest on top
    total = 0
    for h in heights:
        covered = 1
        # Towers that stand taller than the new limit must come down to it.
        while stack and stack[-1][0] >= h:
            top_h, top_c = stack.pop()
            total -= top_h * top_c
            covered += top_c
        stack.append((h, covered))
        total += h * covered
        totals.append(total)
    return totals


def max_mountain_sum(max_heights: list[int]) -> int:
    left = rising_totals(max_heights)
    right = rising_totals(max_heights[::-1])[::-1]
    return max(left[i] + right[i] - max_heights[i] for i in range(len(max_heights)))
