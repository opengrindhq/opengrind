def num_of_burgers(tomato_slices: int, cheese_slices: int) -> list[int]:
    t, c = tomato_slices, cheese_slices
    if t % 2 or not 2 * c <= t <= 4 * c:
        return []
    jumbo = (t - 2 * c) // 2
    return [jumbo, c - jumbo]
