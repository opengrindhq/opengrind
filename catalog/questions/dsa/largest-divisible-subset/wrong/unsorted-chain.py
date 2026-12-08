def largest_divisible_subset(nums: list[int]) -> list[int]:
    # Wrong on purpose: the chain search runs in the order the values were given, without sorting.
    n = len(nums)
    size = [1] * n
    prev = [-1] * n
    for i in range(n):
        for j in range(i):
            if nums[i] % nums[j] == 0 and size[j] + 1 > size[i]:
                size[i] = size[j] + 1
                prev[i] = j
    best = max(range(n), key=lambda i: size[i])
    chain = []
    i = best
    while i != -1:
        chain.append(nums[i])
        i = prev[i]
    return chain[::-1]
