def maximum_number_of_string_pairs(words: list[str]) -> int:
    count = 0
    for i in range(len(words)):
        for j in range(i + 1, len(words)):
            if words[i] == words[j][::-1]:
                count += 1
    return count
