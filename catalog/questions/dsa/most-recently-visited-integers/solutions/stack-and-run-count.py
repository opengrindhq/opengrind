def last_visited_integers(nums: list[int]) -> list[int]:
    seen = []  # positives in arrival order, so the newest is last
    ans = []
    dashes = 0  # -1s in the current run
    for x in nums:
        if x == -1:
            dashes += 1
            place = len(seen) - dashes  # where the answer sits in seen, if it exists
            answer = seen[place] if place >= 0 else -1
            ans.append(answer)
        else:
            seen.append(x)
            dashes = 0
    return ans
