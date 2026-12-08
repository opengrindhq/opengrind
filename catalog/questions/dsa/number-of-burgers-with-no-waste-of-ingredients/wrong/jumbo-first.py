def num_of_burgers(tomato_slices: int, cheese_slices: int) -> list[int]:
    # Wrong on purpose: make as many jumbo burgers as possible first, then small ones from what is left.
    jumbo = min(tomato_slices // 4, cheese_slices)
    tomatoes_left = tomato_slices - 4 * jumbo
    cheese_left = cheese_slices - jumbo
    if tomatoes_left == 2 * cheese_left:
        return [jumbo, cheese_left]
    return []
