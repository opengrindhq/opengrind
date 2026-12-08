def count_occurrences(parent: str, sub: str) -> int:
    # Wrong on purpose: str.count resumes after each match, so overlapping matches are missed.
    return parent.lower().count(sub.lower())
