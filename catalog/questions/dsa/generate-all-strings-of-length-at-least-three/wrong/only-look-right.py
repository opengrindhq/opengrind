def all_strings(chars: list[str]) -> list[str]:
    # Wrong on purpose: only adds characters from further right in the list, so each choice comes out in one order.
    result = []
    current = []

    def extend(start):
        if len(current) >= 3:
            result.append(''.join(current))
        for i in range(start, len(chars)):
            current.append(chars[i])
            extend(i + 1)
            current.pop()

    extend(0)
    return result
