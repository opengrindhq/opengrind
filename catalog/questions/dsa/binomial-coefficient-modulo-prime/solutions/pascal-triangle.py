def binomial_mod(n: int, r: int, p: int) -> int:
    row = [1]
    for items in range(1, n + 1):
        above = row
        row = [1] * (items + 1)
        for j in range(1, items):
            # Leave the newest item and choose j, or take it and choose j - 1.
            row[j] = (above[j] + above[j - 1]) % p
    return row[r]
