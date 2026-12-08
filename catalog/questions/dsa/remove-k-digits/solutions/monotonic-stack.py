def remove_kdigits(num: str, k: int) -> str:
    kept = []
    for digit in num:
        while k and kept and kept[-1] > digit:
            kept.pop()
            k -= 1
        kept.append(digit)
    if k:
        kept = kept[:-k]
    return "".join(kept).lstrip("0") or "0"
