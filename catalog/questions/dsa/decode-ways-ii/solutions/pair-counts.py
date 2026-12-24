def num_decodings(s: str) -> int:
    MOD = 10**9 + 7

    def single(c: str) -> int:
        # How many letters c can be on its own.
        if c == "*":
            return 9
        return 0 if c == "0" else 1

    def pair(p: str, c: str) -> int:
        # How many codes from 10 to 26 the two characters p and c can make.
        if p == "1":
            return 9 if c == "*" else 1
        if p == "2":
            if c == "*":
                return 6
            return 1 if c <= "6" else 0
        if p == "*":
            if c == "*":
                return 15
            return 2 if c <= "6" else 1
        return 0

    # prev1: the ways for the characters so far. prev2: the ways without the last of them.
    prev2, prev1 = 1, single(s[0])
    for i in range(1, len(s)):
        p, c = s[i - 1], s[i]  # the last two characters
        alone = single(c)      # the last piece is c on its own
        paired = pair(p, c)    # the last piece is p and c together
        cur = (alone * prev1 + paired * prev2) % MOD
        prev2, prev1 = prev1, cur
    return prev1
