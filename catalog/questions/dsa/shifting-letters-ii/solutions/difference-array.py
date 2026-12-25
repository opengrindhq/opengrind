def shifting_letters(s: str, shifts: list[list[int]]) -> str:
    n = len(s)
    changes = [0] * (n + 1)
    for start, end, direction in shifts:
        step = 1 if direction == 1 else -1
        past = end + 1  # the first letter after the range
        changes[start] += step
        changes[past] -= step
    out = []
    net = 0
    for i, ch in enumerate(s):
        net += changes[i]
        place = ord(ch) - ord("a")
        moved = place + net
        letter = moved % 26  # wraps past z and before a
        out.append(chr(ord("a") + letter))
    return "".join(out)
