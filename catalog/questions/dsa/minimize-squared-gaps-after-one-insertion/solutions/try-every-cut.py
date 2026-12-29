def minimize_squared_gaps_after_one_insertion(nums: list[int]) -> int:
    total = 0
    most = 0
    for i in range(1, len(nums)):
        left, right = nums[i - 1], nums[i]
        gap = abs(right - left)
        square = gap * gap
        total += square
        # A number put inside this gap cuts it into two pieces: try every size of the first one.
        cuts = [piece * piece + (gap - piece) * (gap - piece) for piece in range(gap + 1)]
        cheapest = min(cuts)
        saved = square - cheapest
        most = max(most, saved)
    return total - most
