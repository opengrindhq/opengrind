def min_jumps(heights: list[int], climb: int, slide: int) -> int:
    net = climb - slide
    total = 0
    for h in heights:
        if h <= climb:
            total += 1
        else:
            # Full climb-and-slide cycles, then one jump that clears the wall.
            total += 1 + (h - climb + net - 1) // net
    return total
