def are_occurrences_equal(s: str) -> bool:
    # Wrong on purpose: checks if total length is divisible by unique character count.
    distinct = len(set(s))
    return len(s) % distinct == 0
