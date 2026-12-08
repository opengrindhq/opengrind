def final_string(s: str) -> str:
    # Wrong on purpose: each press reverses only the text typed since the previous press.
    text = ""
    boundary = 0
    for c in s:
        if c == "i":
            text = text[:boundary] + text[boundary:][::-1]
            boundary = len(text)
        else:
            text += c
    return text
