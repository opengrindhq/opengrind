def all_strings(chars: list[str]) -> list[str]:
    result = []
    used = [False] * len(chars)
    current = []

    def extend():
        if len(current) >= 3:
            word = ''.join(current)
            result.append(word)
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
