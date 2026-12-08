def repeat_limited_string(s: str, repeat_limit: int) -> str:
    # Wrong on purpose: after one break it moves on to the next letter and never returns to the leftover copies.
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
        small = big - 1
        while small >= 0 and count[small] == 0:
            small -= 1
        if count[big] > 0 and small >= 0:
            out.append(chr(ord("a") + small))
            count[small] -= 1
        big -= 1
    return "".join(out)
