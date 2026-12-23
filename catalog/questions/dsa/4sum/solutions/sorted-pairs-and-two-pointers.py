def four_sum(nums: list[int], target: int) -> list[list[int]]:
    values = sorted(nums)
    n = len(values)
    answer = []
    for i in range(n - 3):
        repeat = i > 0 and values[i] == values[i - 1]
        if repeat:  # every group that starts with this value is already found
            continue
        for j in range(i + 1, n - 2):
            repeat_pair = j > i + 1 and values[j] == values[j - 1]
            if repeat_pair:  # every group with this fixed pair is already found
                continue
            left, right = j + 1, n - 1
            while left < right:
                low, high = values[left], values[right]
                total = values[i] + values[j] + low + high
                if total < target:
                    left += 1
                elif total > target:
                    right -= 1
                else:
                    answer.append([values[i], values[j], low, high])
                    left += 1
                    right -= 1
                    # Pass every copy of the two values just used.
                    while left < right and values[left] == values[left - 1]:
                        left += 1
                    while left < right and values[right] == values[right + 1]:
                        right -= 1
    return answer
