def min_swaps(s: str) -> int:
    # Wrong on purpose: only the alternating target that starts with zero is ever considered.
    n = len(s)
    target = "".join("0" if i % 2 == 0 else "1" for i in range(n))
    if target.count("1") != s.count("1"):
        return -1
    return sum(1 for a, b in zip(s, target) if a == "1" and b == "0")
