def count_vowel_strings(n: int) -> int:
    counts = [1, 1, 1, 1, 1]  # in-order strings of one letter that end in each vowel
    for length in range(2, n + 1):
        total = 0
        new_counts = []
        for v in range(5):
            same = counts[v]  # one letter shorter, already ending in vowel v
            total += same     # total held those ending in an earlier vowel
            new_counts.append(total)
        counts = new_counts
    answer = sum(counts)
    return answer
