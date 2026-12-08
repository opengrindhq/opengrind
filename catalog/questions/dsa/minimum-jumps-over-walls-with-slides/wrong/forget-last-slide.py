def min_jumps(heights: list[int], climb: int, slide: int) -> int:
    # Wrong on purpose: counts every jump as a full climb and slide, even the jump that clears the wall.
    net = climb - slide
    return sum(-(-h // net) for h in heights)
