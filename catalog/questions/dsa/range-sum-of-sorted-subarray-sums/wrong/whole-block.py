def range_sum(nums, n, left, right):
    # Wrong on purpose: a value is added in full whenever its block touches the window, even if the window cuts the block.
    count = [0] * (sum(nums) + 1)
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            count[total] += 1
    seen = 0
    answer = 0
    for v in range(1, len(count)):
        c = count[v]
        if c == 0:
            continue
        if seen + c >= left and seen + 1 <= right:
            answer += v * c
        seen += c
    return answer % (10**9 + 7)
