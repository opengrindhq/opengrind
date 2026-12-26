def largest_good_integer(num: str) -> str:
    best = ""
    for i in range(len(num) - 2):
        block = num[i:i + 3]
        if num[i] == num[i + 1] == num[i + 2] and block > best:
            best = block
    return best
