def blank_to_none(text: str | None) -> str | None:
    return None if text is None or not text.strip() else text.strip()
