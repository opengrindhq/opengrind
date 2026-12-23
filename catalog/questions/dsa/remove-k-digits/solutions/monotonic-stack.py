def remove_kdigits(num: str, k: int) -> str:
    kept = []
    for digit in num:
        while k > 0 and kept and kept[-1] > digit:
            kept.pop()
            k -= 1
        kept.append(digit)
    keep = len(kept) - k
    smallest = "".join(kept[:keep]).lstrip("0")
    return smallest or "0"
