def count_prefix_suffix_pairs(words: list[str]) -> int:
    # Wrong on purpose: the suffix check is missing.
    count = 0
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            if words[j].startswith(words[i]):
                count += 1
    return count
