def stone_game_v(stone_value: list[int]) -> int:
    # Wrong on purpose: always cut where the two sides are closest in total, then keep the lighter side.
    def solve(row):
        if len(row) == 1:
            return 0
        total = sum(row)
        best_cut, best_gap, running = 0, None, 0
        for k in range(len(row) - 1):
            running += row[k]
            gap = abs(2 * running - total)
            if best_gap is None or gap < best_gap:
                best_cut, best_gap = k, gap
        left, right = row[:best_cut + 1], row[best_cut + 1:]
        left_sum, right_sum = sum(left), sum(right)
        if left_sum < right_sum:
            return left_sum + solve(left)
        if left_sum > right_sum:
            return right_sum + solve(right)
        return max(left_sum + solve(left), right_sum + solve(right))

    return solve(stone_value)
