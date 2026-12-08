def maximum_number_of_string_pairs(words: list[str]) -> int:
    # Wrong on purpose: counts every word whose reverse is in the list, so both members of a pair count.
    return sum(1 for word in words if word[::-1] in words)
