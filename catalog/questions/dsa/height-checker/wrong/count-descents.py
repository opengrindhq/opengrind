def height_checker(heights: list[int]) -> int:
    # Wrong on purpose: counts the places where the row goes down, not the places out of order.
    return sum(1 for i in range(len(heights) - 1) if heights[i] > heights[i + 1])
