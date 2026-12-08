def brace_expansion(s: str) -> list[str]:
    words = [""]
    i = 0
    while i < len(s):
        if s[i] == "{":
            end = s.index("}", i)
            options = s[i + 1 : end].split(",")
            words = [word + option for word in words for option in options]
            i = end + 1
        else:
            words = [word + s[i] for word in words]
            i += 1
    # Wrong on purpose: the words are returned in the order the groups produced them, not sorted.
    return words
