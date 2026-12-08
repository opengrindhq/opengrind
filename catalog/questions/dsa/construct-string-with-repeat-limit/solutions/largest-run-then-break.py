def repeat_limited_string(s: str, repeat_limit: int) -> str:
    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1
    out = []
    big = 25
    while big >= 0:
        if count[big] == 0:
            big -= 1
            continue
        # Write the largest letter that is left, up to the limit.
        take = min(count[big], repeat_limit)
        out.append(chr(ord("a") + big) * take)
        count[big] -= take
        if count[big] == 0:
            big -= 1
            continue
        # Copies are left, so one smaller letter must break the run before the largest letter continues.
        small = big - 1
        while small >= 0 and count[small] == 0:
            small -= 1
        if small < 0:
            break
        out.append(chr(ord("a") + small))
        count[small] -= 1
    return "".join(out)
