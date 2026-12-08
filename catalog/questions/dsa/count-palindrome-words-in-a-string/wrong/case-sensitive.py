def count_palindrome_words(s: str) -> int:
    # Wrong on purpose: compares letter case, so Noon does not count.
    return sum(1 for w in s.split() if w == w[::-1])
