def count_vowel_strings(n: int) -> int:
    counts = [1, 1, 1, 1, 1]  # sorted strings of length 1 that end in each vowel
    for _ in range(n - 1):
        total = 0
        new_counts = []
        for v in range(5):
            total += counts[v]
            new_counts.append(total)
        counts = new_counts
    return sum(counts)
