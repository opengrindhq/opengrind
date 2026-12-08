def best_rotation(nums: list[int]) -> int:
    best_k, best_score = 0, -1
    for k in range(len(nums)):
        rotated = nums[k:] + nums[:k]
        score = sum(1 for pos, value in enumerate(rotated) if value <= pos)
        if score > best_score:
            best_k, best_score = k, score
    return best_k
