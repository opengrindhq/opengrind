def flip_and_invert_image(image: list[list[int]]) -> list[list[int]]:
    result = []
    for row in image:
        copy = list(row)
        left, right = 0, len(copy) - 1
        while left <= right:
            a, b = copy[left], copy[right]
            copy[left], copy[right] = 1 - b, 1 - a
            left += 1
            right -= 1
        result.append(copy)
    return result
