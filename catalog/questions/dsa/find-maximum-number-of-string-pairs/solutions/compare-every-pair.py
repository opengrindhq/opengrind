def maximum_number_of_string_pairs(words: list[str]) -> int:
    pairs = 0
    for i in range(len(words) - 1):
        for j in range(i + 1, len(words)):
            reverse = words[j][::-1]
            if words[i] == reverse:
                pairs += 1
    return pairs
