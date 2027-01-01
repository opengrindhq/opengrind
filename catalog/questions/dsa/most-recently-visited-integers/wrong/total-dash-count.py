def last_visited_integers(nums: list[int]) -> list[int]:
    # Wrong on purpose: the count counts every -1 so far, not only the run that is still going.
    seen = []
    ans = []
    dashes = 0
    for x in nums:
        if x == -1:
            dashes += 1
            place = len(seen) - dashes
            answer = seen[place] if place >= 0 else -1
            ans.append(answer)
        else:
            seen.append(x)
    return ans
