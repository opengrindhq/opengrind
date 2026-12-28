def num_of_burgers(tomato_slices: int, cheese_slices: int) -> list[int]:
    # One cheese slice goes in each burger, so every try makes cheese_slices burgers.
    for jumbo in range(cheese_slices + 1):
        small = cheese_slices - jumbo
        used = 4 * jumbo + 2 * small
        if used == tomato_slices:
            return [jumbo, small]
    return []
