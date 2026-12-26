def remove_palindrome_sub(s: str) -> int:
    # Wrong: takes one turn per kind of letter,
    # but one turn can take both kinds when s is a palindrome
    return len(set(s))
