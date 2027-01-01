def cycle_length_queries(n, queries):
    out = []
    for a, b in queries:
        edges = 0
        while a != b:
            larger = a if a > b else b
            parent = larger // 2
            if a > b:
                a = parent
            else:
                b = parent
            edges += 1
        length = edges + 1
        out.append(length)
    return out
