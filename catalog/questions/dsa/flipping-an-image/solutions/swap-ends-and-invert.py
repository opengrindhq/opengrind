def flip_and_invert_image(image: list[list[int]]) -> list[list[int]]:
    result = [list(row) for row in image]
    for r in range(len(result)):
        row = result[r]
        left, right = 0, len(row) - 1
        while left <= right:  # equal on the middle cell, which still needs inverting
            first, last = row[left], row[right]
            row[left], row[right] = 1 - last, 1 - first
            left += 1
            right -= 1
    return result
