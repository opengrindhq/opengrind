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
    merged = {}
    for s in first:
        obj = parse(s)
        merged[obj["id"]] = obj
    for s in second:
        obj = parse(s)
        old = merged.get(obj["id"], {})
        obj.update(old)
        merged[obj["id"]] = obj
    return [write(merged[i]) for i in sorted(merged)]
