def height_checker(heights: list[int]) -> int:
    tally = [0] * 101
    for seen in heights:
        tally[seen] += 1
    mismatches = 0
    place = 0
    for height in range(1, 101):
        for _ in range(tally[height]):
            expected = height
            current = heights[place]
            if current != expected:
                mismatches += 1
            place += 1
    return mismatches
