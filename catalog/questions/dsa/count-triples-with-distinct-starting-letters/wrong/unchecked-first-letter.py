def count_triples(strings: list[str]) -> int:
    # Wrong on purpose: reads the first character without checking for an empty name.
    counts = {letter: 0 for letter in "cakes"}
    for name in strings:
        if name[0] in counts:
            counts[name[0]] += 1
    vals = list(counts.values())
    total = 0
    for i in range(5):
        for j in range(i + 1, 5):
            for k in range(j + 1, 5):
                total += vals[i] * vals[j] * vals[k]
    return total
