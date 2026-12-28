def is_rational_equal(s: str, t: str) -> bool:
    # Wrong on purpose: compare the first forty decimal digits of each number as text.
    return expand(s) == expand(t)


def expand(text: str) -> str:
    repeating = ""
    if "(" in text:
        text, rest = text.split("(")
        repeating = rest[:-1]
    whole, _, digits = text.partition(".")
    filler = repeating * 40 if repeating else "0" * 40
    written = (whole + "." + digits + filler)[:41]
    return written
