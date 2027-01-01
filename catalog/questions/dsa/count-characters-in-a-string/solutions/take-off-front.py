def count_characters(s: str) -> int:
    rest = s
    count = 0
    while rest != "":
        rest = rest[1:]  # a new string, without the first character
        count += 1
    return count
