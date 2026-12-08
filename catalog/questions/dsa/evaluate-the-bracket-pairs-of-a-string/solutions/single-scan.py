def evaluate(s: str, knowledge: list[list[str]]) -> str:
    values = {key: value for key, value in knowledge}
    parts = []
    i = 0
    while i < len(s):
        if s[i] == "(":
            close = s.index(")", i)
            parts.append(values.get(s[i + 1:close], "?"))
            i = close + 1
        else:
            parts.append(s[i])
            i += 1
    return "".join(parts)
