def nth_number(n: int) -> str:
    # ways[k][s]: strings of k digits (leading zeros allowed) whose digits add up to s
    ways = [[1] + [0] * 10]
    place = n  # where the answer stands among the numbers not skipped yet
    length = 1
    while True:
        # The first digit d is 1 to 9; the other length - 1 digits add up to 10 - d.
        count = sum(ways[length - 1][10 - d] for d in range(1, 10))
        if place <= count:
            break
        place -= count
        # The next row: put a digit d in front of a string that is one digit shorter.
        ways.append([sum(ways[length - 1][s - d] for d in range(10) if d <= s) for s in range(11)])
        length += 1
    digits = []
    rem = 10
    for pos in range(length):
        left = length - pos - 1
        start = 1 if pos == 0 else 0
        for d in range(start, 10):
            if d > rem:
                break
            rest = rem - d  # what the digits after this one must add up to
            block = ways[left][rest]
            if place <= block:
                digits.append(str(d))
                rem = rest
                break
            place -= block
    return ''.join(digits)
