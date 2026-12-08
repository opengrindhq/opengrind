# Wrong on purpose: the current prefix is recorded before it is matched, so the empty substring counts when k is 0.
def count_odd_substrings(s: str, k: int) -> int:
    masks = [m for m in range(32) if bin(m).count('1') == k]
    seen = [0] * 32
    seen[0] = 1
    cur = 0
    ans = 0
    for ch in s:
        cur ^= 1 << (ord(ch) - 97)
        seen[cur] += 1
        for m in masks:
            ans += seen[cur ^ m]
    return ans
