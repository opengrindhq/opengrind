def pairs_with_sum(values: list[int], k: int) -> list[list[int]]:
    left, right = 0, len(values) - 1
    result = []
    while left < right:
        total = values[left] + values[right]
        if total == k:
            result.append([values[left], values[right]])
            left += 1
            right -= 1
        elif total < k:
            left += 1
        else:
            right -= 1
    return result
