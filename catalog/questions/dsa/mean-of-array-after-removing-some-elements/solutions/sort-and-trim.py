def trim_mean(arr: list[int]) -> float:
    ordered = sorted(arr)
    cut = len(arr) // 20
    kept = ordered[cut:len(arr) - cut]
    return sum(kept) / len(kept)
