def count_palindrome_words(s: str) -> int:
    # Wrong on purpose: splits on single spaces, so an empty piece counts as a palindrome.
    return sum(1 for w in s.split(" ") if w.lower() == w.lower()[::-1])
