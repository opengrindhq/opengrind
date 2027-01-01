def count_characters(s: str) -> int:
    # Wrong on purpose: counts only letters, so spaces, digits and symbols are skipped.
    count = 0
    for ch in s:
        if ch.isalpha():
            count += 1
    return count
