def num_decodings(s: str) -> int:
    MOD = 10**9 + 7
    total = 0
    pending = [(0, "")]  # walks to go on with: where the next piece starts, and the pieces taken
    while pending:
        i, path = pending.pop()
        if i == len(s):
            total += 1  # every character is used: path is one decoding
            continue
        firsts = range(1, 10) if s[i] == "*" else [int(s[i])]
        for a in firsts:
            if a != 0:
                pending.append((i + 1, path + f"{a} "))  # the piece is one character
        if i + 1 < len(s):
            seconds = range(1, 10) if s[i + 1] == "*" else [int(s[i + 1])]
            for a in firsts:
                for b in seconds:
                    if 10 <= a * 10 + b <= 26:
                        pending.append((i + 2, path + f"{a * 10 + b} "))  # the piece is a pair
    return total % MOD
