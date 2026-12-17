def is_palindrome(s):
    left, right = 0, len(s) - 1
    while left < right:
        first, last = s[left].lower(), s[right].lower()
        if not first.isalnum():
            left += 1  # only this end moves: the other hasn't met its partner yet
        elif not last.isalnum():
            right -= 1
        elif first != last:
            return False
        else:
            left += 1
            right -= 1
    return True
