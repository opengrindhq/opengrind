def max_water(heights: list[int]) -> int:
    # Wrong on purpose: the widest tank, the first and last wall, is assumed to be the biggest.
    return (len(heights) - 1) * min(heights[0], heights[-1])
