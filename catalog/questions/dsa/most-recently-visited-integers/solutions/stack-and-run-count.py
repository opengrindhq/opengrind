def last_visited_integers(nums: list[int]) -> list[int]:
    seen = []  # positives in arrival order, so the newest is last
    ans = []
    dashes = 0  # -1s in the current run
    for x in nums:
        if x == -1:
            dashes += 1
            ans.append(seen[-dashes] if dashes <= len(seen) else -1)
        else:
            seen.append(x)
            dashes = 0
    return ans
