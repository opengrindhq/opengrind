def get_encrypted_string(s: str, k: int) -> str:
    n = len(s)
    result = []
    for i in range(n):
        target = i + k
        spot = target % n
        letter = s[spot]
        result.append(letter)
    return "".join(result)
