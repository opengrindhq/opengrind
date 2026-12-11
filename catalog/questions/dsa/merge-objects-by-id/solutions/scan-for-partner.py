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
    used = [False] * len(b)
    out = []
    for x in a:
        obj = dict(x)
        for j, y in enumerate(b):
            if y["id"] == x["id"]:
                obj.update(y)
                used[j] = True
                break
        out.append(obj)
    out += [y for j, y in enumerate(b) if not used[j]]
    out.sort(key=lambda o: o["id"])
    return [write(o) for o in out]
