def best_rotation(nums: list[int]) -> int:
    best_k, best_score = 0, -1
    for k in range(len(nums)):
        rotated = nums[k:] + nums[:k]
        score = 0
        for pos, value in enumerate(rotated):
            if value <= pos:
                score += 1
        # Only a higher score replaces the best, so a tie keeps the smaller rotation.
        if score > best_score:
            best_k, best_score = k, score
    return best_k
