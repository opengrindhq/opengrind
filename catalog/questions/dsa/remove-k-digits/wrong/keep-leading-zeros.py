def remove_kdigits(num: str, k: int) -> str:
    # Wrong on purpose: the zeros left at the front are kept, so the answer can start with zeros.
    kept = []
    for digit in num:
        while k and kept and kept[-1] > digit:
            kept.pop()
            k -= 1
        kept.append(digit)
    if k:
        kept = kept[:-k]
    return "".join(kept) or "0"
