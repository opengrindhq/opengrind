def length_of_last_word(s: str) -> int:
    # Wrong on purpose: returns the longest word instead of the last one.
    return max(len(word) for word in s.split())
