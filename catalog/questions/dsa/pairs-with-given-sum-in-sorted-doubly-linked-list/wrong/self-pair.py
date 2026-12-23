def pairs_with_sum(values: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: the loop keeps going when both pointers meet, so a node can pair with itself.
    left, right = 0, len(values) - 1
    result = []
    while left <= right:
        low = values[left]
        high = values[right]
        total = low + high
        if total == k:
            result.append([low, high])
            left += 1
            right -= 1
        elif total < k:
            left += 1
        else:
            right -= 1
    return result
