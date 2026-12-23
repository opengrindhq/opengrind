import re


def decode_string(s: str) -> str:
    group = re.compile(r"(\d+)\[([a-z]*)\]")  # a count, then brackets with only letters inside
    while "[" in s:
        expanded, done = "", 0
        for found in group.finditer(s):
            start, end = found.span()
            times, text = int(found.group(1)), found.group(2)
            copies = text * times
            expanded += s[done:start] + copies
            done = end
        s = expanded + s[done:]
    return s
