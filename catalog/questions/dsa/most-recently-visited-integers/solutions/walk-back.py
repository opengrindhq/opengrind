def last_visited_integers(nums: list[int]) -> list[int]:
    ans = []
    for i, x in enumerate(nums):
        if x != -1:
            continue
        start = i  # where this run of -1s begins
        while start > 0 and nums[start - 1] == -1:
            start -= 1
        k = i - start + 1

        found = 0  # positives met on the way back
        j = start
        while j > 0 and found < k:
            j -= 1
            if nums[j] != -1:
                found += 1
        answer = nums[j] if found == k else -1
        ans.append(answer)
    return ans
