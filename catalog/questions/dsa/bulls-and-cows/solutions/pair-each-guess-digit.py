def get_hint(secret: str, guess: str) -> str:
    n = len(secret)
    bulls = sum(1 for i in range(n) if secret[i] == guess[i])
    used = [False] * n  # secret positions that already made a cow
    cows = 0
    for i in range(n):
        partner = -1  # the secret position that guess[i] pairs with
        if secret[i] == guess[i]:
            continue
        for j in range(n):
            if not used[j] and secret[j] != guess[j] and secret[j] == guess[i]:
                partner = j
                used[j] = True
                cows += 1
                break
    return f"{bulls}A{cows}B"
