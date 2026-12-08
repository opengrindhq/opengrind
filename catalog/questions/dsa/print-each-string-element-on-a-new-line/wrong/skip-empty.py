def print_lines(words: list[str]) -> str:
    # Wrong on purpose: empty strings are left out, so their blank lines vanish.
    out = ""
    for word in words:
        if word:
            out += word + "\n"
    return out
