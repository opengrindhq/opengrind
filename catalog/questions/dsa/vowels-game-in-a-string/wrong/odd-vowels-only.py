def does_alice_win(s: str) -> bool:
    # Wrong on purpose: Alice is treated as winning only when the vowel count is odd.
    count = sum(1 for c in s if c in "aeiou")
    return count % 2 == 1
