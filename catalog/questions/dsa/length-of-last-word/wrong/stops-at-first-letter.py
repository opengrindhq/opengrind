def length_of_last_word(s: str) -> int:
    # Wrong on purpose: the second loop stops at position 0, so a word that begins there loses its first letter.
    end = len(s) - 1
    while s[end] == " ":
        end -= 1
    start = end
    while start > 0 and s[start] != " ":
        start -= 1
    return end - start
