def smallest_number(pattern: str) -> str:
    # Wrong on purpose: when the pattern ends in D, the digits still held are never released.
    out = []
    held = []
    for i in range(len(pattern)):
        held.append(i + 1)
        if pattern[i] == "I":
            while held:
                out.append(str(held.pop()))
    out.append(str(len(pattern) + 1))
    return "".join(out)
