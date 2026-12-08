def is_palindrome(s):
    # Wrong on purpose: keeps letters only, so digits are dropped as well.
    cleaned = [c.lower() for c in s if c.isalpha()]
    return cleaned == cleaned[::-1]
