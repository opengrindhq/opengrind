def all_strings(chars: list[str]) -> list[str]:
    # Wrong on purpose: stops one character short, so strings that use every character are never recorded.
    result = []
    used = [False] * len(chars)
    current = []

    def extend():
        if 3 <= len(current) < len(chars):
            result.append(''.join(current))
        for i in range(len(chars)):
            if used[i]:
                continue
            used[i] = True
            current.append(chars[i])
            extend()
            current.pop()
            used[i] = False

    extend()
    return result
