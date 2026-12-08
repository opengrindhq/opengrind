def range_sum(nums, n, left, right):
    count = [0] * (sum(nums) + 1)
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            count[total] += 1
    # Walk the values in order. Value v fills the positions seen+1 .. seen+c in the sorted list.
    seen = 0
    answer = 0
    for v in range(1, len(count)):
        c = count[v]
        if c == 0:
            continue
        lo = max(seen + 1, left)
        hi = min(seen + c, right)
        if lo <= hi:
            answer += v * (hi - lo + 1)
        seen += c
    return answer % (10**9 + 7)
