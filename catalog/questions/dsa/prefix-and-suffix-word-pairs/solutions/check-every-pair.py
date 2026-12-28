def count_prefix_suffix_pairs(words: list[str]) -> int:
    total = 0
    for i in range(len(words) - 1):
        for j in range(i + 1, len(words)):
            earlier, later = words[i], words[j]
            # Where the earlier word would begin if it ended the later one. Below 0, it doesn't fit.
            tail = len(later) - len(earlier)
            starts = later.startswith(earlier)
            ends = later.endswith(earlier)
            if starts and ends:
                total += 1
    return total
