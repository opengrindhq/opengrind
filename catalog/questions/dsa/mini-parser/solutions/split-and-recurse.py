def split_top(body):
    parts, depth, start = [], 0, 0
    for i, ch in enumerate(body):
        if ch == "[":
            depth += 1
        elif ch == "]":
            depth -= 1
        elif ch == "," and depth == 0:
            parts.append(body[start:i])
            start = i + 1
    parts.append(body[start:])
    return parts


def deserialize(s):
    if s[0] != "[":
        return NestedInteger(int(s))
    result = NestedInteger()
    body = s[1:-1]
    if body:
        for part in split_top(body):
            result.add(deserialize(part))
    return result
