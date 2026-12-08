def count_turned_away(arr: list[int], k: int) -> int:
    # Wrong on purpose: every second occurrence gives a computer back, even for a turned-away value.
    seen = set()
    busy = 0
    turned = 0
    for v in arr:
        if v not in seen:
            seen.add(v)
            if busy < k:
                busy += 1
            else:
                turned += 1
        else:
            busy -= 1
    return turned
