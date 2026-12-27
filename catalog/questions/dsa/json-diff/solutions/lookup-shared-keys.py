def clean(text: str) -> str:
    return "".join(c for c in text if c not in ' "')


def parse(s: str) -> dict[str, int]:
    parts, table = s[s.index("{") + 1 : s.rindex("}")].split(","), {}
    for part in parts:
        colon = part.find(":")
        if colon < 0:
            continue
        key = clean(part[:colon])
        value = int(clean(part[colon + 1 :]))
        table[key] = value
    return table


def json_diff(a: str, b: str) -> list[str]:
    x = parse(a)
    y = parse(b)
    out = []
    for key, value in x.items():
        other = y.get(key)
        if other is not None and other != value:
            out.append(key)
    return sorted(out)
