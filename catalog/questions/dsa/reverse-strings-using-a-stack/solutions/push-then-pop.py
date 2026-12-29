def reverse_strings(strings: list[str]) -> list[str]:
    result = []
    for s in strings:
        stack = []
        out = []
        for ch in s:
            stack.append(ch)
        while stack:
            out.append(stack.pop())
        result.append("".join(out))
    return result
