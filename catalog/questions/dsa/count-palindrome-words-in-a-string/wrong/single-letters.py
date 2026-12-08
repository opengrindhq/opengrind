def count_palindrome_words(s: str) -> int:
    # Wrong on purpose: ignores one-letter words.
    return sum(1 for w in s.split() if len(w) > 1 and w.lower() == w.lower()[::-1])
