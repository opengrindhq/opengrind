def three_sum(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: the same sorted sweep, but repeated values are never skipped.
    values = sorted(nums)
    n = len(values)
    answer = []
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left < right:
            total = values[i] + values[left] + values[right]
            if total < 0:
                left += 1
            elif total > 0:
                right -= 1
            else:
                answer.append([values[i], values[left], values[right]])
                left += 1
                right -= 1
    return answer
