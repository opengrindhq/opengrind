def smallest_number(pattern: str) -> str:
    out = []
    held = []
    for i in range(len(pattern) + 1):
        digit = i + 1
        held.append(digit)
        if i == len(pattern) or pattern[i] == "I":
            while held:
                out.append(str(held.pop()))
    return "".join(out)
