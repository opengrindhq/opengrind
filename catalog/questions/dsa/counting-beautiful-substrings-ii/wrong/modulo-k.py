def beautiful_substrings(s: str, k: int) -> int:
    # Wrong on purpose: the vowel count is kept modulo k itself, not modulo the root of k.
    seen = {(0, 0): 1}
    vowels = balance = total = 0
    for ch in s:
        if ch in "aeiou":
            vowels += 1
            balance += 1
        else:
            balance -= 1
        key = (balance, vowels % k)
        total += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return total
