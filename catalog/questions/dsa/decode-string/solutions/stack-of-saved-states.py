def decode_string(s: str) -> str:
    saved = []
    text, count = "", 0
    for ch in s:
        if ch.isdigit():
            count = count * 10 + int(ch)
        elif ch == "[":
            saved.append((text, count))
            text, count = "", 0
        elif ch == "]":
            outer, times = saved.pop()
            text = outer + text * times
        else:
            text += ch
    return text
