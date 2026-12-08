import re


def decode_string(s: str) -> str:
    group = re.compile(r"(\d+)\[([a-z]*)\]")
    while "[" in s:
        s = group.sub(lambda m: int(m.group(1)) * m.group(2), s)
    return s
