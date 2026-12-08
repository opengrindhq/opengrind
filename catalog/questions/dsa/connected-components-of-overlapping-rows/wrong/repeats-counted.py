def number_of_components(properties, k):
    # Wrong on purpose: a value repeated in a row is counted once for each copy.
    n = len(properties)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    components = n
    for i in range(n):
        for j in range(i + 1, n):
            other = set(properties[j])
            common = sum(1 for v in properties[i] if v in other)
            if common >= k:
                a, b = find(i), find(j)
                if a != b:
                    parent[a] = b
                    components -= 1
    return components
