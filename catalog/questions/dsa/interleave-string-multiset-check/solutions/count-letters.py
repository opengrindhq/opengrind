def multiset_check(a: str, b: str, c: str) -> str:
    counts = [0] * 26
    for ch in a + b:
        counts[ord(ch) - ord('A')] += 1
    for ch in c:
        counts[ord(ch) - ord('A')] -= 1
    return 'YES' if all(x == 0 for x in counts) else 'NO'
