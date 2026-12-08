def shifting_letters(s: str, shifts: list[list[int]]) -> str:
    # Wrong on purpose: a letter is wrapped around the alphabet only once, so a total shift past one lap is missed.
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
        value = ord(ch) - ord("a") + net
        if value < 0:
            value += 26
        elif value > 25:
            value -= 26
        out.append(chr(ord("a") + value))
    return "".join(out)
