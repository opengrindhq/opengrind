def parse(text: str) -> list:
    """Reads the object into nested lists of (key, value) pairs; a leaf value is its text."""
    root = []
    stack = []
    key = None
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        if c == "{":
            child = []
            if stack:
                stack[-1].append((key, child))
            else:
                root = child
            stack.append(child)
            key = None
            i += 1
        elif c == "}":
            stack.pop()
            i += 1
        elif c == '"':
            j = text.index('"', i + 1)
            if key is None:
                key = text[i + 1 : j]
            else:
                stack[-1].append((key, text[i : j + 1]))
                key = None
            i = j + 1
        elif c in " \t\n\r,:":
            i += 1
        else:
            j = i
            while j < n and text[j] not in " \t\n\r,}":
                j += 1
            stack[-1].append((key, text[i:j]))
            key = None
            i = j
    return root


def flatten_object(text: str) -> list[str]:
    entries = parse(text)
    # Each pass opens every object one level, until no object is left.
    while any(isinstance(v, list) for _, v in entries):
        opened = []
        for k, v in entries:
            if isinstance(v, list):
                opened.extend((k + "." + ck, cv) for ck, cv in v)
            else:
                opened.append((k, v))
        entries = opened
    return [k + "=" + v for k, v in entries]
