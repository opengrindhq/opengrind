def count_triples(strings: list[str]) -> int:
    counts = {letter: 0 for letter in "cakes"}
    for name in strings:
        if name and name[0] in counts:
            counts[name[0]] += 1
    vals = list(counts.values())
    total = 0
    for i in range(5):
        for j in range(i + 1, 5):
            for k in range(j + 1, 5):
                ways = vals[i] * vals[j] * vals[k]
                total += ways
    return total
