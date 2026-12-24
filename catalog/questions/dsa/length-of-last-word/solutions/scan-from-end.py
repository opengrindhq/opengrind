def length_of_last_word(s: str) -> int:
    end = len(s) - 1
    while s[end] == " ":
        end -= 1
    start = end
    while start >= 0 and s[start] != " ":
        start -= 1
    length = end - start  # start is one place before the word, so nothing to add
    return length
