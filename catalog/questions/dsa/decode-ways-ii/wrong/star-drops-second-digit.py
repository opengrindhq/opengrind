def num_decodings(s: str) -> int:
    # wrong: a star followed by a digit only counts the code that starts with 1
    MOD = 10**9 + 7

    def single(c: str) -> int:
        if c == "*":
            return 9
        return 0 if c == "0" else 1

    def pair(p: str, c: str) -> int:
        if p == "1":
            return 9 if c == "*" else 1
        if p == "2":
            if c == "*":
                return 6
            return 1 if c <= "6" else 0
        if p == "*":
            if c == "*":
                return 15
            return 1  # wrong: forgets the code that starts with 2
        return 0

    prev2, prev1 = 1, single(s[0])
    for i in range(1, len(s)):
        cur = (single(s[i]) * prev1 + pair(s[i - 1], s[i]) * prev2) % MOD
        prev2, prev1 = prev1, cur
    return prev1
