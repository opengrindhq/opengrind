def is_palindrome(s):
    # Wrong on purpose: compares the whole string, spaces and punctuation included.
    lowered = s.lower()
    return lowered == lowered[::-1]
