def count_good_subsequences(binary):
    MOD = 10**9 + 7
    # ends[b]: different good strings that start with 1 and end in bit b.
    ends = [0, 0]
    lone_zero = 0  # becomes 1 once a 0 is read: the single string 0 is good too
    for ch in binary:
        bit = 1 if ch == "1" else 0
        if bit == 0:
            lone_zero = 1
        total = (ends[0] + ends[1]) % MOD
        # Every string so far gains this bit, and a 1 is also a string by itself.
        # The old strings ending in this bit are among them, so the old count is replaced.
        ends[bit] = (total + bit) % MOD
    return (ends[0] + ends[1] + lone_zero) % MOD
