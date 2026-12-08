def count_char(s: str, c: str) -> int:
    # Wrong on purpose: the loop stops one character early, so a match on the last character is missed.
    count = 0
    for i in range(len(s) - 1):
        if s[i] == c:
            count += 1
    return count
