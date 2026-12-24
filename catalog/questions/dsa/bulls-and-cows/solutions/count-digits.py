def get_hint(secret: str, guess: str) -> str:
    bulls = 0
    secret_left = [0] * 10
    guess_left = [0] * 10
    for i in range(len(secret)):
        if secret[i] == guess[i]:
            bulls += 1
        else:
            secret_left[int(secret[i])] += 1
            guess_left[int(guess[i])] += 1
    cows = 0
    for d in range(10):
        pairs = min(secret_left[d], guess_left[d])  # each pair uses one d from each string
        cows += pairs
    return f"{bulls}A{cows}B"
