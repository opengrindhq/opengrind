def can_form_palindrome(s):
    # Wrong on purpose: any repeated letter is treated as enough.
    seen = set()
    for ch in s:
        if ch in seen:
            return True
        seen.add(ch)
    return False
