def count_odd_substrings(s: str, k: int) -> int:
    masks = [m for m in range(32) if bin(m).count('1') == k]
    seen = [0] * 32
    seen[0] = 1
    cur = 0
    ans = 0
    for ch in s:
        cur ^= 1 << (ord(ch) - 97)
        for m in masks:
            ans += seen[cur ^ m]
        seen[cur] += 1
    return ans
