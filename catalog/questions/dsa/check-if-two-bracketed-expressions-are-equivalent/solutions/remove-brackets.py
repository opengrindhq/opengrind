def _flatten(expr: str) -> str:
    while "(" in expr:
        start = expr.rindex("(")  # the last bracket to open has no bracket inside it
        end = expr.index(")", start)
        inside = _with_sign(expr[start + 1:end])
        before = expr[:start]
        opened = _flip(inside) if before.endswith("-") else inside
        if before.endswith("+") or before.endswith("-"):
            before = before[:-1]
        shorter = before + opened + expr[end + 1:]
        expr = shorter
    return _with_sign(expr)


def _with_sign(text: str) -> str:
    return text if text.startswith("+") or text.startswith("-") else "+" + text


def _flip(text: str) -> str:
    out = []
    for ch in text:
        if ch == "+":
            out.append("-")
        elif ch == "-":
            out.append("+")
        else:
            out.append(ch)
    return "".join(out)


def _net(flat: str) -> dict:
    net = {}
    for i in range(1, len(flat), 2):  # a sign, a letter, a sign, a letter
        letter = flat[i]
        net[letter] = net.get(letter, 0) + (-1 if flat[i - 1] == "-" else 1)
    return {letter: total for letter, total in net.items() if total != 0}


def check_equivalent(s1: str, s2: str) -> bool:
    return _net(_flatten(s1)) == _net(_flatten(s2))
