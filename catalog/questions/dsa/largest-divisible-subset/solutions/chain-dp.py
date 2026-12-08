def largest_divisible_subset(nums: list[int]) -> list[int]:
    values = sorted(nums)
    n = len(values)
    size = [1] * n
    prev = [-1] * n
    for i in range(n):
        # A smaller value can only divide a larger one, so only earlier values are candidates.
        for j in range(i):
            if values[i] % values[j] == 0 and size[j] + 1 > size[i]:
                size[i] = size[j] + 1
                prev[i] = j
    best = max(range(n), key=lambda i: size[i])
    chain = []
    i = best
    while i != -1:
        chain.append(values[i])
        i = prev[i]
    return chain[::-1]
