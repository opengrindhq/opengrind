def get_encrypted_string(s: str, k: int) -> str:
    # Wrong on purpose: looks k places back instead of forward.
    n = len(s)
    return "".join(s[(i - k) % n] for i in range(n))
