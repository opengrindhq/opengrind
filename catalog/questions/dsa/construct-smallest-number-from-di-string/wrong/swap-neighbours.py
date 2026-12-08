def smallest_number(pattern: str) -> str:
    # Wrong on purpose: starts from 1 to n+1 and swaps each D with the digit after it, once.
    n = len(pattern)
    num = list(range(1, n + 2))
    for i in range(n):
        if pattern[i] == "D":
            num[i], num[i + 1] = num[i + 1], num[i]
    return "".join(str(d) for d in num)
