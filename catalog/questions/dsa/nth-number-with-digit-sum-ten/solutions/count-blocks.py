def nth_number(n: int) -> str:
    # ways[k][s]: strings of k digits (leading zeros allowed) whose digits add up to s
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
        start = 1 if pos == 0 else 0
        for d in range(start, 10):
            if d > rem:
                break
            c = ways[left][rem - d]
            if n <= c:
                digits.append(str(d))
                rem -= d
                break
            n -= c
    return ''.join(digits)
