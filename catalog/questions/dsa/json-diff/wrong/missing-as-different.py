def clean(text: str) -> str:
    return "".join(c for c in text if c not in ' "')


def parse(s: str) -> dict[str, int]:
    body = s[s.index("{") + 1 : s.rindex("}")]
    out = {}
    for part in body.split(","):
        if ":" in part:
            key, value = part.split(":", 1)
            out[clean(key)] = int(clean(value))
    return out


def json_diff(a: str, b: str) -> list[str]:
    # Wrong on purpose: keys missing from one object are treated as different values.
    x, y = parse(a), parse(b)
    keys = set(x) | set(y)
    return sorted(k for k in keys if x.get(k) != y.get(k))
