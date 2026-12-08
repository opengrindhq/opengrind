def rotate_string(text: str, d: int) -> list[str]:
    # Wrong on purpose: the cut is made at D directly, even when D is past the end.
    n = len(text)
    return [text[d:] + text[:d], text[n - d:] + text[:n - d]]
