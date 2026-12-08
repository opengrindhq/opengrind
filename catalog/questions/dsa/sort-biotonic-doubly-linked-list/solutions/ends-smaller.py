def sort_biotonic(values: list[int]) -> list[int]:
    left, right = 0, len(values) - 1
    out = []
    while left <= right:
        if values[left] <= values[right]:
            out.append(values[left])
            left += 1
        else:
            out.append(values[right])
            right -= 1
    return out
