def brace_expansion(s: str) -> list[str]:
    words = [""]
    i = 0
    # Wrong on purpose: reading stops at the last closing brace, so letters after it are never added.
    stop = s.rfind("}")
    while i < stop:
        if s[i] == "{":
            end = s.index("}", i)
            options = s[i + 1 : end].split(",")
            words = [word + option for word in words for option in options]
            i = end + 1
        else:
            words = [word + s[i] for word in words]
            i += 1
    return sorted(words)
