def smallest_number(pattern: str) -> str:
    # Wrong on purpose: when the pattern ends in D, the digits still held are never written.
    out = []
    held = []
    for i in range(len(pattern)):
        digit = i + 1
        held.append(digit)
        if pattern[i] == "I":
            while held:
                out.append(str(held.pop()))
    out.append(str(len(pattern) + 1))
    return "".join(out)
