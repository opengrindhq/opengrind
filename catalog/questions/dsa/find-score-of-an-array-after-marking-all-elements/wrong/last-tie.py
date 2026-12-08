def find_score(nums: list[int]) -> int:
    # Wrong on purpose: among equal values it takes the right-most position first.
    n = len(nums)
    order = sorted(range(n), key=lambda i: (nums[i], -i))
    marked = [False] * n
    score = 0
    for i in order:
        if marked[i]:
            continue
        score += nums[i]
        for j in range(max(0, i - 1), min(n, i + 2)):
            marked[j] = True
    return score
