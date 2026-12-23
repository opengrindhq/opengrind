def two_sum(numbers, target):
    left, right = 0, len(numbers) - 1
    while left < right:
        low = numbers[left]
        high = numbers[right]
        total = low + high
        if total == target:
            return [left + 1, right + 1]
        if total < target:
            left += 1
        else:
            right -= 1
    return []
