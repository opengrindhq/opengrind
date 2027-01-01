def digit_count(num: str) -> bool:
    counts = [0] * 10
    for ch in num:
        digit = int(ch)
        counts[digit] += 1
    for i in range(len(num)):
        need = int(num[i])
        count = counts[i]
        if count != need:
            return False
    return True
