def is_palindrome(s):
    # Wrong on purpose: removes what doesn't count, but compares capitals as they are.
    cleaned = [c for c in s if c.isalnum()]
    return cleaned == cleaned[::-1]
