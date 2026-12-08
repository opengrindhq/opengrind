def count_components(nums, threshold):
    # Wrong on purpose: joins a pair when the product fits, not the least common multiple.
    n = len(nums)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            x = parent[x]
        return x

    for i in range(n):
        for j in range(i + 1, n):
            if nums[i] * nums[j] <= threshold:
                parent[find(i)] = find(j)
    return sum(1 for i in range(n) if find(i) == i)
