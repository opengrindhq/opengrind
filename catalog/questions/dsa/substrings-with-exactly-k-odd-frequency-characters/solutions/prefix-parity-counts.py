def count_odd_substrings(s: str, k: int) -> int:
    masks = [m for m in range(32) if bin(m).count("1") == k]  # every set of exactly k letters
    seen = [0] * 32  # how many times each running set of odd letters came up
    seen[0] = 1  # the empty start: no letter read, none odd
    cur = 0  # one bit per letter: 1 when its count so far is odd
    ans = 0
    for ch in s:
        cur ^= 1 << (ord(ch) - ord("a"))
        found = 0  # earlier sets that differ from this one in exactly k letters
        for m in masks:
            found += seen[cur ^ m]
        ans += found
        seen[cur] += 1
    return ans
