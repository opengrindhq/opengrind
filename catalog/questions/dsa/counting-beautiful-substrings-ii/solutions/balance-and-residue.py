def beautiful_substrings(s: str, k: int) -> int:
    # The smallest number whose square is a multiple of k. v * v is a multiple of k exactly when v is a multiple of it.
    root = next(r for r in range(1, k + 1) if r * r % k == 0)
    seen = {(0, 0): 1}  # (balance, remainder) -> times it came up; the first is before any letter
    vowels = balance = count = 0
    for ch in s:
        if ch in "aeiou":
            vowels += 1
            balance += 1
        else:
            balance -= 1
        remainder = vowels % root
        key = (balance, remainder)
        found = seen.get(key, 0)
        count += found
        seen[key] = found + 1
    return count
