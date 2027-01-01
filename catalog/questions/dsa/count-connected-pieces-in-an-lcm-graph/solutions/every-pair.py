def count_components(nums, threshold):
    def gcd(a, b):
        while b:
            a, b = b, a % b
        return a

    n = len(nums)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for i in range(n - 1):
        for j in range(i + 1, n):
            # Divide first, so the numbers stay small.
            common = nums[i] // gcd(nums[i], nums[j]) * nums[j]
            if common <= threshold:
                root_i, root_j = find(i), find(j)
                if root_i != root_j:
                    parent[root_i] = root_j
    return sum(1 for i in range(n) if find(i) == i)
