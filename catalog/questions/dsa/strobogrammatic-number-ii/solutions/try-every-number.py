def find_strobogrammatic(n: int) -> list[str]:
    turn = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    result = []
    # Tries every number of up to n digits, then keeps the ones that read the same turned.
    for k in range(10**n):
        s = str(k).zfill(n)
        if (n == 1 or s[0] != "0") and all(turn.get(c) == s[n - 1 - i] for i, c in enumerate(s)):
            found = s
            result.append(found)
    return result
