def decode_string(s: str) -> str:
    # Wrong on purpose: each digit replaces the count instead of extending it.
    saved = []
    text, count = "", 0
    for ch in s:
        if ch.isdigit():
            count = int(ch)
        elif ch == "[":
            saved.append((text, count))
            text, count = "", 0
        elif ch == "]":
            outer, times = saved.pop()
            text = outer + text * times
        else:
            text += ch
    return text
