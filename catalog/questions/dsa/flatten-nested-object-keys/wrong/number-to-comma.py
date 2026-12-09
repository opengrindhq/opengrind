def flatten_object(text: str) -> list[str]:
    out = []
    prefixes = []  # one path prefix per open object, ending in a dot below the top
    key = None  # the key waiting for its value
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        if c == "{":
            prefixes.append(prefixes[-1] + key + "." if prefixes else "")
            key = None
            i += 1
        elif c == "}":
            prefixes.pop()
            i += 1
        elif c == '"':
            j = text.index('"', i + 1)
            if key is None:
                key = text[i + 1 : j]
            else:
                out.append(prefixes[-1] + key + "=" + text[i : j + 1])
                key = None
            i = j + 1
        elif c in " \t\n\r,:":
            i += 1
        else:
            # Wrong on purpose: a number, true, false or null runs to the next comma or brace, spaces included.
            j = i
            while j < n and text[j] not in ",}":
                j += 1
            out.append(prefixes[-1] + key + "=" + text[i:j])
            key = None
            i = j
    return out
