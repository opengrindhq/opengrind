def evaluate(s: str, knowledge: list[list[str]]) -> str:
    values = {key: value for key, value in knowledge}
    parts = []
    i = 0
    while i < len(s):
        ch = s[i]
        if ch == "(":
            close = s.index(")", i)
            key = s[i + 1:close]
            parts.append(values.get(key, "?"))
            i = close + 1
        else:
            parts.append(ch)
            i += 1
    return "".join(parts)
