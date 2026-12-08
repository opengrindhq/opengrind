def largest_good_integer(num: str) -> str:
    # Wrong on purpose: stops at the first good block instead of keeping the largest.
    for i in range(len(num) - 2):
        if num[i] == num[i + 1] == num[i + 2]:
            return num[i:i + 3]
    return ""
