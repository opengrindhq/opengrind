def evaluate(s: str, knowledge: list[list[str]]) -> str:
    # Wrong on purpose: an unknown key is written out instead of becoming a question mark.
    values = {key: value for key, value in knowledge}
    parts = []
    i = 0
    while i < len(s):
        if s[i] == "(":
            close = s.index(")", i)
            key = s[i + 1:close]
            parts.append(values.get(key, key))
            i = close + 1
        else:
            parts.append(s[i])
            i += 1
    return "".join(parts)
