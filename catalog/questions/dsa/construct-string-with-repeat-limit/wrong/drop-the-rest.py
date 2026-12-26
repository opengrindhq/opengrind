def repeat_limited_string(s: str, repeat_limit: int) -> str:
    # Wrong on purpose: after one break letter it moves on to the next letter and never comes back for the copies left over.
    count = [0] * 26
    for ch in s:
        count[ord(ch) - ord("a")] += 1
    out = []
    big = 25
    last = -1  # the letter just written, none so far
    while big >= 0:
        if count[big] == 0:
            big -= 1
            continue
        take = min(count[big], repeat_limit)
        out.append(chr(ord("a") + big) * take)
        count[big] -= take
        last = big
        small = big - 1
        while small >= 0 and count[small] == 0:
            small -= 1
        if count[big] > 0 and small >= 0:
            out.append(chr(ord("a") + small))
            count[small] -= 1
            last = small
        big -= 1
    return "".join(out)
