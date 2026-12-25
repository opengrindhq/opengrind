def are_occurrences_equal(s: str) -> bool:
    counts = {}
    for letter in s:
        count = counts.get(letter, 0) + 1
        counts[letter] = count
    target = next(iter(counts.values()))  # the count of the first letter; any letter's would do
    for other, other_count in counts.items():
        if other_count != target:
            return False  # two letters with different counts settle it
    return True
