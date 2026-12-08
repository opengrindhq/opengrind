def num_decodings(s: str) -> int:
    MOD = 10**9 + 7
    total = 0
    pending = [0]  # positions where a new piece starts
    while pending:
        i = pending.pop()
        if i == len(s):
            total += 1
            continue
        firsts = range(1, 10) if s[i] == "*" else [int(s[i])]
        for a in firsts:
            if a != 0:
                pending.append(i + 1)
        if i + 1 < len(s):
            seconds = range(1, 10) if s[i + 1] == "*" else [int(s[i + 1])]
            for a in firsts:
                for b in seconds:
                    if 10 <= a * 10 + b <= 26:
                        pending.append(i + 2)
    return total % MOD
