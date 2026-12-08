import re


def tokenize(text: str, delimiters: str) -> list[str]:
    # Wrong on purpose: cut at each delimiter and keep the empty pieces.
    if not delimiters:
        return [text] if text else []
    return re.split('[' + re.escape(delimiters) + ']', text)
