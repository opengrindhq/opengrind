def maximum_number_of_string_pairs(words: list[str]) -> int:
    waiting = set()
    pairs = 0
    for word in words:
        reverse = word[::-1]
        if reverse in waiting:
            waiting.remove(reverse)
            pairs += 1
        else:
            waiting.add(word)
    return pairs
