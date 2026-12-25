def are_occurrences_equal(s: str) -> bool:
    # Wrong on purpose: asks for at least two different letters.
    distinct = set(s)
    if len(distinct) < 2:
        return False
    counts = [s.count(letter) for letter in distinct]
    return all(count == counts[0] for count in counts)
