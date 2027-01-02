def max_chosen(heights: list[int]) -> int:
    best = 0
    for largest in heights:
        # The chosen values must lie between lowest and largest.
        lowest = largest - 5
        count = 0
        for height in heights:
            if lowest <= height <= largest:
                count += 1
        best = max(best, count)
    return best
