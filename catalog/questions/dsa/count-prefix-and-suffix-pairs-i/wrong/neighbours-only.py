def count_prefix_suffix_pairs(words: list[str]) -> int:
    # Wrong on purpose: only neighbouring words are compared.
    count = 0
    for i in range(len(words) - 1):
        j = i + 1
        if words[j].startswith(words[i]) and words[j].endswith(words[i]):
            count += 1
    return count
