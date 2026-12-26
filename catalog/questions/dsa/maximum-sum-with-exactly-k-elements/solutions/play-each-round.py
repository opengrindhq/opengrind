def maximize_sum(nums: list[int], k: int) -> int:
    values = list(nums)
    score = 0
    for _ in range(k):
        # Find where the largest number in the list is now.
        best = 0
        for i in range(1, len(values)):
            if values[i] > values[best]:
                best = i
        pick = values[best]
        score += pick
        values[best] = pick + 1
    return score
