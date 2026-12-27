MOD = 10**9 + 7


def count_palindromic_subsequences(s: str) -> int:
    n = len(s)
    # A set keeps each palindrome once, however many ways it can be made.
    found = set()
    # Each bit of mask says whether that letter of s is kept. Mask 0 keeps nothing, so start at 1.
    for mask in range(1, 1 << n):
        picked = [i for i in range(n) if mask >> i & 1]
        kept = "".join(s[i] for i in picked)
        backwards = kept[::-1]
        if kept == backwards:
            found.add(kept)
    return len(found) % MOD
