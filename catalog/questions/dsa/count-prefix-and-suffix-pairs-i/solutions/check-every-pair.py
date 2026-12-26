def count_prefix_suffix_pairs(words: list[str]) -> int:
    count = 0
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            earlier = words[i]
            later = words[j]
            starts = later.startswith(earlier)
            ends = later.endswith(earlier)
            if starts and ends:
                count += 1
    return count
