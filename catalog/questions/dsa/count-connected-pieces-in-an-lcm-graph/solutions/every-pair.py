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

    for i in range(n):
        for j in range(i + 1, n):
            a, b = nums[i], nums[j]
            if a // gcd(a, b) * b <= threshold:
                ra, rb = find(i), find(j)
                if ra != rb:
                    parent[ra] = rb
    return sum(1 for i in range(n) if find(i) == i)
