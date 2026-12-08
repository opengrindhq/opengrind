"""Splits the text of a formula (without its leading =) into tokens."""
from dataclasses import dataclass

NUMBER = "number"      # 12, 3.5
NAME = "name"          # B7, or a function's name such as SUM
RANGE = "range"        # A1:B3
OPERATOR = "operator"  # + - * /
OPEN, CLOSE, COMMA = "(", ")", ","


@dataclass(frozen=True)
class Token:
    kind: str
    text: str


class TokenError(ValueError):
    pass


def _starts_number(text, i):
    ch = text[i]
    if ch.isdigit() or ch == ".":
        return True
    return ch == "-" and i + 1 < len(text) and text[i + 1].isdigit()


def _word_end(text, i):
    while i < len(text) and text[i].isalnum():
        i += 1
    return i


def tokenize(text):
    tokens = []
    i = 0
    while i < len(text):
        ch = text[i]
        if ch.isspace():
            i += 1
        elif _starts_number(text, i):
            end = i + 1
            while end < len(text) and (text[end].isdigit() or text[end] == "."):
                end += 1
            tokens.append(Token(NUMBER, text[i:end]))
            i = end
        elif ch.isalpha():
            end = _word_end(text, i)
            word = text[i:end].upper()
            if end < len(text) and text[end] == ":":
                second_end = _word_end(text, end + 1)
                tokens.append(Token(RANGE, word + ":" + text[end + 1:second_end].upper()))
                end = second_end
            else:
                tokens.append(Token(NAME, word))
            i = end
        elif ch in "+-*/":
            tokens.append(Token(OPERATOR, ch))
            i += 1
        elif ch in (OPEN, CLOSE, COMMA):
            tokens.append(Token(ch, ch))
            i += 1
        else:
            raise TokenError(f"unexpected {ch!r} at {i}")
    return tokens
