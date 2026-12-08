def max_water(heights: list[int]) -> int:
    # Wrong on purpose: build the tank from the two tallest walls.
    order = sorted(range(len(heights)), key=lambda i: heights[i], reverse=True)
    a, b = sorted(order[:2])
    return (b - a) * min(heights[a], heights[b])
