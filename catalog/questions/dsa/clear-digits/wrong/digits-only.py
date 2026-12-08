def clear_digits(s: str) -> str:
    # Wrong on purpose: drops the digits but never removes the letters they should take.
    return "".join(ch for ch in s if not ch.isdigit())
