def sort_biotonic(values: list[int]) -> list[int]:
    left, right = 0, len(values) - 1  # the head and the tail
    result = []
    while left <= right:
        first = values[left]
        last = values[right]
        # The waiting values still have one peak, so the smallest is at one of the two ends.
        if first <= last:
            result.append(first)
            left += 1  # on to the next node
        else:
            result.append(last)
            right -= 1  # back to the previous node
    return result
