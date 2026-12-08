def query_string(s: str, n: int) -> bool:
    # Wrong on purpose: counts every piece of s that spells a number from 1 to n, repeats included,
    # and answers yes once the count reaches n.
    count = 0
    for i in range(len(s)):
        if s[i] != "1":
            continue
        value = 0
        for j in range(i, len(s)):
            value = value * 2 + int(s[j])
            if value > n:
                break
            count += 1
    return count >= n
