def count_components(n, edges):
    label = list(range(n))
    for a, b in edges:
        old, keep = label[b], label[a]
        if old != keep:
            for i in range(n):
                if label[i] == old:
                    label[i] = keep
    return len(set(label))
