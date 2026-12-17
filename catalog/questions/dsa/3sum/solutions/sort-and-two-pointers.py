def three_sum(nums: list[int]) -> list[list[int]]:
    values = sorted(nums)
    n = len(values)
    answer = []
    for i in range(n - 2):
        repeat = i > 0 and values[i] == values[i - 1]
        if repeat:  # every set with this value is already found
            continue
        left, right = i + 1, n - 1
        while left < right:
            low, high = values[left], values[right]
            total = values[i] + low + high
            if total < 0:
                left += 1
            elif total > 0:
                right -= 1
            else:
                answer.append([values[i], low, high])
                left += 1
                right -= 1
                while left < right and values[left] == values[left - 1]:
                    left += 1
                while left < right and values[right] == values[right + 1]:
                    right -= 1
    return answer
