def rotate_string(text: str, d: int) -> list[str]:
    # Wrong on purpose: the cut is made at d directly, even when d is past the end.
    n = len(text)
    return [text[d:] + text[:d], text[n - d:] + text[:n - d]]
