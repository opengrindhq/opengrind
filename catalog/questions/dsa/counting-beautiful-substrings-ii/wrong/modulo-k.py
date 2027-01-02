def beautiful_substrings(s: str, k: int) -> int:
    # Wrong on purpose: the vowel count is kept modulo k itself, not modulo the root of k.
    seen = {(0, 0): 1}
    vowels = balance = count = 0
    for ch in s:
        if ch in "aeiou":
            vowels += 1
            balance += 1
        else:
            balance -= 1
        remainder = vowels % k
        key = (balance, remainder)
        found = seen.get(key, 0)
        count += found
        seen[key] = found + 1
    return count
