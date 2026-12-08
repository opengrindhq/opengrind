def count_good_subsequences(binary):
    # Wrong on purpose: the lone zero is always added, even when the string has no zero.
    MOD = 10**9 + 7
    ends = [0, 0]
    for ch in binary:
        bit = 1 if ch == "1" else 0
        total = ends[0] + ends[1]
        ends[bit] = (total + bit) % MOD
    return (ends[0] + ends[1] + 1) % MOD
