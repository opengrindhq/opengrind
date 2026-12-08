def num_of_burgers(tomato_slices: int, cheese_slices: int) -> list[int]:
    # Wrong on purpose: never checks that the tomato count is even, so rounding down hides a wasted slice.
    jumbo = (tomato_slices - 2 * cheese_slices) // 2
    small = cheese_slices - jumbo
    if jumbo < 0 or small < 0:
        return []
    return [jumbo, small]
