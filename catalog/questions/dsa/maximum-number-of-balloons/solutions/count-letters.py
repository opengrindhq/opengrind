def max_number_of_balloons(text: str) -> int:
    counts = {}
    for letter in text:
        counts[letter] = counts.get(letter, 0) + 1

    copies = len(text)  # more than enough: every letter below can only lower it
    for wanted, needed in (("b", 1), ("a", 1), ("l", 2), ("o", 2), ("n", 1)):
        have = counts.get(wanted, 0)
        limit = have // needed  # the copies this one letter is enough for
        copies = min(copies, limit)
    return copies
