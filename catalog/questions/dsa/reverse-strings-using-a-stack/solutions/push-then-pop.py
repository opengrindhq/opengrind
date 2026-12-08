def reverse_strings(strings: list[str]) -> list[str]:
    result = []
    for s in strings:
        stack = []
        for ch in s:
            stack.append(ch)
        out = []
        while stack:
            out.append(stack.pop())
        result.append("".join(out))
    return result
