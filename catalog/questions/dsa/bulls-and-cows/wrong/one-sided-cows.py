def get_hint(secret: str, guess: str) -> str:
    # Wrong on purpose: each unmatched guess digit is a cow if the secret has that digit anywhere.
    bulls = 0
    cows = 0
    for a, b in zip(secret, guess):
        if a == b:
            bulls += 1
        elif b in secret:
            cows += 1
    return f"{bulls}A{cows}B"
