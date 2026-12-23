def remove_kdigits(num: str, k: int) -> str:
    # Wrong on purpose: drops the k largest digits, as if the biggest digit were always the one to remove.
    dropped = set(sorted(range(len(num)), key=lambda i: num[i], reverse=True)[:k])
    kept = []
    for i, digit in enumerate(num):
        if i not in dropped:
            kept.append(digit)
    left = "".join(kept)
    return left.lstrip("0") or "0"
