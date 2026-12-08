def rotate_string(text: str, d: int) -> list[str]:
    # Wrong on purpose: the right rotation is computed as another left rotation.
    k = d % len(text)
    return [text[k:] + text[:k], text[k:] + text[:k]]
