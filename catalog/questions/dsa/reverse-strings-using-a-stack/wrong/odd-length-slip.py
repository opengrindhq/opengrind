def reverse_strings(strings: list[str]) -> list[str]:
    # Wrong on purpose: for an odd-length word, one letter too few is taken back off.
    result = []
    for s in strings:
        stack = []
        for ch in s:
            stack.append(ch)
        out = []
        for _ in range(len(s) - len(s) % 2):
            out.append(stack.pop())
        result.append("".join(out))
    return result
