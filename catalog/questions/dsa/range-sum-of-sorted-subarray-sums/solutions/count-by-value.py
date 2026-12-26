def range_sum(nums, n, left, right):
    largest = sum(nums)  # no piece adds up to more than the whole array
    count = [0] * (largest + 1)
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            count[total] += 1
    # Walk the values in order. Value v fills positions first to last of the sorted list.
    seen = 0
    answer = 0
    for v in range(1, largest + 1):
        c = count[v]
        if c == 0:
            continue
        first = seen + 1
        last = seen + c
        lo = max(first, left)
        hi = min(last, right)
        if lo <= hi:
            inside = hi - lo + 1
            answer += v * inside
        seen = last
    return answer % (10**9 + 7)
