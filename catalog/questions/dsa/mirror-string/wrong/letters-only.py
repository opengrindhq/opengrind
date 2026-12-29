def is_mirror(s: str) -> bool:
    # Wrong on purpose: checks each letter, but never that the reversed string is the same.
    return all(letter in "AHIMOTUVWXY" for letter in s)
