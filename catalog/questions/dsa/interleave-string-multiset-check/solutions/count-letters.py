def multiset_check(a: str, b: str, c: str) -> str:
    counts = [0] * 26  # one count for each letter, A to Z
    for ch in a + b:
        slot = ord(ch) - ord('A')
        counts[slot] += 1  # c must use one more of this letter
    for ch in c:
        slot = ord(ch) - ord('A')
        counts[slot] -= 1  # c uses one of this letter
    return 'YES' if all(x == 0 for x in counts) else 'NO'
