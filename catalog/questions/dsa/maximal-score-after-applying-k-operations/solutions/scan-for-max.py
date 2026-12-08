def max_kelements(nums, k):
    values = list(nums)
    score = 0
    for _ in range(k):
        best = 0
        for i in range(1, len(values)):
            if values[i] > values[best]:
                best = i
        score += values[best]
        values[best] = (values[best] + 2) // 3
    return score
