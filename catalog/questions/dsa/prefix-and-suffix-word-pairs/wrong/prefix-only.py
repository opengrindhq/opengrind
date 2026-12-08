def count_prefix_suffix_pairs(words: list[str]) -> int:
    # Wrong on purpose: an earlier word counts whenever it starts a later word, and the end is never checked.
    total = 0
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            if words[j].startswith(words[i]):
                total += 1
    return total
