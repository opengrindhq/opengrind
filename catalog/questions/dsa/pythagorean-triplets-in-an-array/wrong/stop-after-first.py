def find_triplets(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: once a largest value has one triple, stop looking for more with it.
    values = sorted(set(nums))
    squares = [v * v for v in values]
    result = []
    for k in range(len(values) - 1, 1, -1):
        left, right = 0, k - 1
        while left < right:
            total = squares[left] + squares[right]
            if total == squares[k]:
                result.append([values[left], values[right], values[k]])
                break
            elif total < squares[k]:
                left += 1
            else:
                right -= 1
    return result
