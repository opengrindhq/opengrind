def count_components(nums, threshold):
    n = len(nums)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # first_at[m]: a list node already known to divide m, for every m up to the threshold.
    first_at = [-1] * (threshold + 1)
    for i, value in enumerate(nums):
        if value > threshold:
            continue
        for m in range(value, threshold + 1, value):
            if first_at[m] < 0:
                first_at[m] = i
            else:
                a, b = find(i), find(first_at[m])
                if a != b:
                    parent[a] = b
    return sum(1 for i in range(n) if find(i) == i)
