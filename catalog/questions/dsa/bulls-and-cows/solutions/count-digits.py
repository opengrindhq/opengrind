def get_hint(secret: str, guess: str) -> str:
    bulls = 0
    secret_left = [0] * 10
    guess_left = [0] * 10
    for a, b in zip(secret, guess):
        if a == b:
            bulls += 1
        else:
            secret_left[int(a)] += 1
            guess_left[int(b)] += 1
    cows = sum(min(secret_left[d], guess_left[d]) for d in range(10))
    return f"{bulls}A{cows}B"
