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
    a = [parse(s) for s in first]
    b = [parse(s) for s in second]
    out = []
    i = j = 0
    while i < len(a) and j < len(b):
        if a[i]["id"] == b[j]["id"]:
            obj = dict(a[i])
            obj.update(b[j])
            out.append(obj)
            i += 1
            j += 1
        elif a[i]["id"] < b[j]["id"]:
            out.append(a[i])
            i += 1
        else:
            out.append(b[j])
            j += 1
    out += a[i:] + b[j:]
    return [write(o) for o in out]
