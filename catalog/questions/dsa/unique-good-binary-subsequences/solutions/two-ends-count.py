def count_good_subsequences(binary):
    MOD = 10**9 + 7
    # ends[b]: distinct good strings that end in bit b (every one starts with a 1).
    ends = [0, 0]
    for ch in binary:
        bit = 1 if ch == "1" else 0
        total = ends[0] + ends[1]
        ends[bit] = (total + bit) % MOD
    has_zero = "0" in binary
    return (ends[0] + ends[1] + (1 if has_zero else 0)) % MOD
