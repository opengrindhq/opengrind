def get_encrypted_string(s: str, k: int) -> str:
    n = len(s)
    result = []
    for i in range(n):
        spot = i
        letter = s[spot]
        for step in range(1, k + 1):
            spot += 1
            if spot == n:
                spot = 0
            letter = s[spot]
        result.append(letter)
    return "".join(result)
