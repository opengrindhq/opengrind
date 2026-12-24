def flatten_object(text: str) -> list[str]:
    out = []
    prefixes = []  # one path prefix per open object, ending in a dot below the top
    key = None  # the key waiting for its value
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        j = i + 1  # one past the end of the piece that starts at i
        if c == "{":
            prefixes.append(prefixes[-1] + key + "." if prefixes else "")
            key = None
        elif c == "}":
            prefixes.pop()
        elif c == '"':
            j = text.index('"', i + 1) + 1
            if key is None:
                key = text[i + 1 : j - 1]
            else:
                out.append(prefixes[-1] + key + "=" + text[i:j])
                key = None
        elif c not in " \t\n\r,:":
            # A number, true, false or null runs until the next separator.
            while j < n and text[j] not in " \t\n\r,}":
                j += 1
            out.append(prefixes[-1] + key + "=" + text[i:j])
            key = None
        # Step over the spaces, commas and colons before the next piece.
        i = j
        while i < n and text[i] in " \t\n\r,:":
            i += 1
    return out
