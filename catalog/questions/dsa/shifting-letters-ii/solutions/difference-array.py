def shifting_letters(s: str, shifts: list[list[int]]) -> str:
    n = len(s)
    changes = [0] * (n + 1)
    for start, end, direction in shifts:
        step = 1 if direction == 1 else -1
        changes[start] += step
        changes[end + 1] -= step
    out = []
    net = 0
    for i, ch in enumerate(s):
        net += changes[i]
        out.append(chr((ord(ch) - ord("a") + net) % 26 + ord("a")))
    return "".join(out)
