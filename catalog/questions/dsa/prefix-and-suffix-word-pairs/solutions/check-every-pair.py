def count_prefix_suffix_pairs(words: list[str]) -> int:
    total = 0
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            if words[j].startswith(words[i]) and words[j].endswith(words[i]):
                total += 1
    return total
