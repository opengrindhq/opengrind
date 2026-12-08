def number_of_components(properties, k):
    n = len(properties)
    present = [set(row) for row in properties]
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    components = n
    for i in range(n):
        for j in range(i + 1, n):
            if len(present[i] & present[j]) >= k:
                a, b = find(i), find(j)
                if a != b:
                    parent[a] = b
                    components -= 1
    return components
