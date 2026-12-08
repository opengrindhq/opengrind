def remove_palindrome_sub(s: str) -> int:
    # Wrong: assumes any string with both 'a' and 'b' requires 2 steps,
    # missing that a mixed-character string can be a palindrome itself
    return len(set(s))
