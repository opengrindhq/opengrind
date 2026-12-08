def nth_number(n: int) -> str:
    # Wrong on purpose: lets the first digit be 0, as if leading zeros were allowed.
    ways = [[0] * 11 for _ in range(40)]
    ways[0][0] = 1
    for k in range(1, 40):
        for s in range(11):
            ways[k][s] = sum(ways[k - 1][s - d] for d in range(10) if d <= s)
    length = 1
    while True:
        count = sum(ways[length - 1][10 - d] for d in range(1, 10))
        if n <= count:
            break
        n -= count
        length += 1
    digits = []
    rem = 10
    for pos in range(length):
        left = length - pos - 1
        for d in range(0, 10):
            if d > rem:
                break
            c = ways[left][rem - d]
            if n <= c:
                digits.append(str(d))
                rem -= d
                break
            n -= c
    return ''.join(digits)
