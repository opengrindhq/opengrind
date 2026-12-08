def shifting_letters(s: str, shifts: list[list[int]]) -> str:
    # Wrong on purpose: the direction flag is ignored, so every shift moves letters forward.
    n = len(s)
    changes = [0] * (n + 1)
    for start, end, direction in shifts:
        changes[start] += 1
        changes[end + 1] -= 1
    out = []
    net = 0
    for i, ch in enumerate(s):
        net += changes[i]
        out.append(chr((ord(ch) - ord("a") + net) % 26 + ord("a")))
    return "".join(out)
