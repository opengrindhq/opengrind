def min_operations(s: str) -> int:
    n = len(s)
    best = [0] * (n + 1)  # best[k]: the fewest moves that build the first k letters
    for length in range(1, n + 1):
        appended = best[length - 1] + 1
        best[length] = appended
        half = length // 2
        extra = length % 2  # 1 when the length is odd
        same = 0
        if extra == 0:
            # Read both halves together, up to the first letter that differs.
            while same < half and s[same] == s[half + same]:
                same += 1
            if same == half:
                doubled = best[half] + 1
                best[length] = min(appended, doubled)
    return best[n]
