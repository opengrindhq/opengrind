def decode_string(s: str) -> str:
    # Wrong on purpose: the text before an opening bracket is thrown away.
    saved = []
    text, count = "", 0
    for ch in s:
        if ch.isdigit():
            count = count * 10 + int(ch)
        elif ch == "[":
            saved.append(count)
            text, count = "", 0
        elif ch == "]":
            times = saved.pop()
            text = text * times
        else:
            text += ch
    return text
