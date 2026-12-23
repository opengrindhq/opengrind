def largest_odd_number(num: str) -> str:
    for i in range(len(num) - 1, -1, -1):
        digit = int(num[i])
        if digit % 2 == 1:
            return num[: i + 1]
    return ""
