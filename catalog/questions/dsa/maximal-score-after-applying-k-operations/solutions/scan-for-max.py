def max_kelements(nums: list[int], k: int) -> int:
    values = list(nums)
    score = 0
    for move in range(k):
        best = 0
        for i in range(1, len(values)):
            if values[i] > values[best]:
                best = i
        largest = values[best]
        score += largest
        reduced = (largest + 2) // 3  # a third, rounded up
        values[best] = reduced
    return score
