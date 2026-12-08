def flip_and_invert_image(image: list[list[int]]) -> list[list[int]]:
    result = []
    for row in image:
        flipped = list(reversed(row))
        inverted = []
        for value in flipped:
            inverted.append(1 - value)
        result.append(inverted)
    return result
