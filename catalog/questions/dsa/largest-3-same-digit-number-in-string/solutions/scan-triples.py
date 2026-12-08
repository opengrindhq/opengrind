def largest_good_integer(num: str) -> str:
    best = ""
    for i in range(len(num) - 2):
        if num[i] == num[i + 1] == num[i + 2] and num[i:i + 3] > best:
            best = num[i:i + 3]
    return best
