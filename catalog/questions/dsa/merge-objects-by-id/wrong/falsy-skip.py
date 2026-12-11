def parse(s: str) -> dict[str, int]:
    body = s[1:-1]
    out = {}
    if body:
        for part in body.split(", "):
            key, value = part.split(": ")
            out[key[1:-1]] = int(value)
    return out


def write(obj: dict[str, int]) -> str:
    parts = ['"id": %d' % obj["id"]]
    parts += ['"%s": %d' % (k, obj[k]) for k in sorted(obj) if k != "id"]
    return "{" + ", ".join(parts) + "}"


def merge_objects_by_id(first: list[str], second: list[str]) -> list[str]:
    a = {}
    for s in first:
        obj = parse(s)
        a[obj["id"]] = obj
    b = {}
    for s in second:
        obj = parse(s)
        b[obj["id"]] = obj
    out = []
    for i in sorted(set(a) | set(b)):
        x, y = a.get(i, {}), b.get(i, {})
        out.append(write({k: y.get(k) or x.get(k, 0) for k in set(x) | set(y)}))
    return out
