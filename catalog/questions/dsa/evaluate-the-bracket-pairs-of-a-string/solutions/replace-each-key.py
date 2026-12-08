import re


def evaluate(s: str, knowledge: list[list[str]]) -> str:
    for key, value in knowledge:
        s = s.replace("(" + key + ")", value)
    return re.sub(r"\([a-z]+\)", "?", s)
