def get_hint(secret: str, guess: str) -> str:
    # Wrong on purpose: every shared digit counts as a cow, bulls included.
    bulls = sum(1 for a, b in zip(secret, guess) if a == b)
    shared = sum(min(secret.count(d), guess.count(d)) for d in set(guess))
    return f"{bulls}A{shared}B"
