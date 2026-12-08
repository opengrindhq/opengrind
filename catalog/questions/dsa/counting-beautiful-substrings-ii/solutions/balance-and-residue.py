def beautiful_substrings(s: str, k: int) -> int:
    # The smallest r with r * r a multiple of k: a vowel count is a multiple of k's root exactly when its square is.
    root = next(r for r in range(1, k + 1) if r * r % k == 0)
    seen = {(0, 0): 1}
    vowels = balance = total = 0
    for ch in s:
        if ch in "aeiou":
            vowels += 1
            balance += 1
        else:
            balance -= 1
        key = (balance, vowels % root)
        total += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return total
