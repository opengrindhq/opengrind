def digit_count(num: str) -> bool:
    for i in range(len(num)):
        need = int(num[i])
        count = 0
        for ch in num:
            if int(ch) == i:
                count += 1
        if count != need:
            return False
    return True
