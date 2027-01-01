def make_strings_equal(s: str, target: str) -> bool:
    if s == target:
        return True
    keeper = target.find("1")  # this position must end as 1, so it can hold a 1 throughout
    giver = s.find("1")
    if keeper < 0 or giver < 0:
        return False

    n = len(s)
    bits = [int(c) for c in s]
    for step in range(n):
        at = (keeper + step) % n  # the keeper first, then round the rest
        held = bits[at]
        wanted = int(target[at])
        if held == wanted:
            continue
        i = keeper
        j = giver if at == keeper else at
        bits[i], bits[j] = bits[i] | bits[j], bits[i] ^ bits[j]
    return "".join(map(str, bits)) == target
