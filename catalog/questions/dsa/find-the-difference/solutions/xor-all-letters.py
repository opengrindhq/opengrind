def find_the_difference(s: str, t: str) -> str:
    # Two copies of a letter flip the same bits twice, so only the added letter's code is left.
    result = 0
    for letter in s:
        code = ord(letter)
        result ^= code
    for letter in t:
        code = ord(letter)
        result ^= code
    return chr(result)
