def deserialize(s):
    if s[0] != "[":
        return NestedInteger(int(s))
    result = NestedInteger()
    body = s[1:-1]
    if body:
        for part in body.split(","):
            result.add(deserialize(part))
    return result
