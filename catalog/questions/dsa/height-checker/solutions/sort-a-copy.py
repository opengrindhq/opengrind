def height_checker(heights: list[int]) -> int:
    expected = sorted(heights)
    return sum(1 for current, correct in zip(heights, expected) if current != correct)
