def count_components(nums, threshold):
    n = len(nums)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # first_at[m]: the first index whose value divides m, or -1 while there is none.
    first_at = [-1] * (threshold + 1)
    for i, value in enumerate(nums):
        if value > threshold:
            continue
        for m in range(value, threshold + 1, value):
            first = first_at[m]
            if first < 0:
                first_at[m] = i
            else:
                root_i, root_first = find(i), find(first)
                if root_i != root_first:
                    parent[root_i] = root_first
    return sum(1 for i in range(n) if find(i) == i)
