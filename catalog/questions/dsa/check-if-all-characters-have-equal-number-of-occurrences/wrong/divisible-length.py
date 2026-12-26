def are_occurrences_equal(s: str) -> bool:
    # Wrong on purpose: only checks that the length divides evenly by the number of different letters.
    distinct = len(set(s))
    return len(s) % distinct == 0
