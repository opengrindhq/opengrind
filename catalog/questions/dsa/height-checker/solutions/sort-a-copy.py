def height_checker(heights: list[int]) -> int:
    expected = sorted(heights)
    mismatches = 0
    for place in range(len(heights)):
        if heights[place] != expected[place]:
            mismatches += 1
    return mismatches
