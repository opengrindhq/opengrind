def count_good_subsequences(binary):
    MOD = 10**9 + 7
    seen = set()  # different good strings that start with 1
    lone_zero = 0  # becomes 1 once a 0 is read: the single string 0 is good too
    for ch in binary:
        if ch == "0":
            lone_zero = 1
        made = {s + ch for s in seen}
        if ch == "1":
            made.add(ch)  # only a 1 can start a new string
        seen = seen | made  # a set keeps one copy of a string made twice
    return (len(seen) + lone_zero) % MOD
