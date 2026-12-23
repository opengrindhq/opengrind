import re

# A group whose arguments are only t, f and commas: that is always an innermost group.
INNERMOST = re.compile(r"([&|!]\([tf,]*\))")


def value(group: str) -> str:
    op, args = group[0], group[2:-1].split(",")
    values = [arg == "t" for arg in args]
    if op == "!":
        result = not values[0]
    elif op == "&":
        result = all(values)
    else:
        result = any(values)
    return "t" if result else "f"


def parse_bool_expr(expression: str) -> bool:
    s = expression
    while len(s) > 1:
        # Cut the string into innermost groups and the text between them.
        pieces = [piece for piece in INNERMOST.split(s) if piece]
        letters = {group: value(group) for group in INNERMOST.findall(s)}
        # Each group becomes its letter; the text between the groups stays as it is.
        finished = [letters.get(piece, piece) for piece in pieces]
        s = "".join(finished)
    return s == "t"
