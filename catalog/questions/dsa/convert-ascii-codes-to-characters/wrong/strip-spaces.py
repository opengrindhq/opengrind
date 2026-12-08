def ascii_to_string(codes: list[int]) -> str:
    # Wrong on purpose: strips spaces from the ends, which removes spaces that belong in the answer.
    return ''.join(chr(code) for code in codes).strip()
