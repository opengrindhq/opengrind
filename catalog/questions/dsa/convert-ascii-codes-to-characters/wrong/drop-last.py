def ascii_to_string(codes: list[int]) -> str:
    # Wrong on purpose: the loop stops one number early, so the last character is lost.
    return ''.join(chr(codes[i]) for i in range(len(codes) - 1))
