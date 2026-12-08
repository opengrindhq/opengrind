def count_characters(s: str) -> int:
    # Wrong on purpose: counts only letters, so spaces, digits and symbols are skipped.
    return sum(1 for c in s if c.isalpha())
