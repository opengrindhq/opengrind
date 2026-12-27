import re


def evaluate(s: str, knowledge: list[list[str]]) -> str:
    for key, value in knowledge:
        pair = "(" + key + ")"
        s = s.replace(pair, value)
    s = re.sub(r"\([a-z]+\)", "?", s)
    return s
