def has_one_char_difference(strings: list[str]) -> bool:
    unique = list(dict.fromkeys(strings))
    seen = set()
    for word in unique:
        for i in range(len(word)):
            hidden = word[:i] + "*" + word[i + 1:]
            if hidden in seen:
                return True
            seen.add(hidden)
    return False
