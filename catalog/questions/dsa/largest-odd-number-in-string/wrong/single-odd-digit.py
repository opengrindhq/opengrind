def largest_odd_number(num: str) -> str:
    # Wrong on purpose: returns the last odd digit alone.
    for i in range(len(num) - 1, -1, -1):
        if int(num[i]) % 2 == 1:
            return num[i]
    return ""
