def count_triples(n):
    count = 0
    for a in range(1, n + 1):
        for b in range(1, n + 1):
            total = a * a + b * b
            for c in range(1, n + 1):
                if c * c == total:
                    count += 1
    return count
