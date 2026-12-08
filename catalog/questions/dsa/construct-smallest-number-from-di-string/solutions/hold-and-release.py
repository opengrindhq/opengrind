def smallest_number(pattern: str) -> str:
    out = []
    held = []
    for i in range(len(pattern) + 1):
        held.append(i + 1)
        if i == len(pattern) or pattern[i] == "I":
            while held:
                out.append(str(held.pop()))
    return "".join(out)
