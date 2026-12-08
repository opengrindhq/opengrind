def repeat_limited_string(s: str, repeat_limit: int) -> str:
    # Wrong on purpose: breaks a run with the smallest letter that is left, not the largest one below it.
    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1
    out = []
    big = 25
    while big >= 0:
        if count[big] == 0:
            big -= 1
            continue
        take = min(count[big], repeat_limit)
        out.append(chr(ord("a") + big) * take)
        count[big] -= take
        if count[big] == 0:
            big -= 1
            continue
        small = 0
        while small < big and count[small] == 0:
            small += 1
        if small >= big:
            break
        out.append(chr(ord("a") + small))
        count[small] -= 1
    return "".join(out)
