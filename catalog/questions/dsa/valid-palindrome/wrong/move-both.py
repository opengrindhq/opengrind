def is_palindrome(s):
    # Wrong on purpose: when one end is on a character that doesn't count, both ends move.
    left, right = 0, len(s) - 1
    while left < right:
        first, last = s[left].lower(), s[right].lower()
        if first.isalnum() and last.isalnum() and first != last:
            return False
        left += 1
        right -= 1
    return True
