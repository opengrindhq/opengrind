def distinct_after_zero_removal(n: int) -> int:
    seen = set()
    for x in range(1, n + 1):
        result = int(str(x).replace("0", ""))
        seen.add(result)
    return len(seen)
