def range_sum(nums, n, left, right):
    # Wrong on purpose: adds a value for every position in its block, even when only part of the block is wanted.
    largest = sum(nums)
    count = [0] * (largest + 1)
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            count[total] += 1
    seen = 0
    answer = 0
    for v in range(1, largest + 1):
        c = count[v]
        if c == 0:
            continue
        first = seen + 1
        last = seen + c
        if last >= left and first <= right:
            answer += v * c
        seen = last
    return answer % (10**9 + 7)
