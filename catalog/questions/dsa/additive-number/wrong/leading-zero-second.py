def is_additive_number(num: str) -> bool:
    n = len(num)
    for first_len in range(1, n):
        if num[0] == "0" and first_len > 1:
            break
        for second_len in range(1, n - first_len):
            x = int(num[:first_len])
            y = int(num[first_len:first_len + second_len])
            pos = first_len + second_len
            matched = False
            while pos < n:
                needed = str(x + y)
                if not num.startswith(needed, pos):
                    break
                x, y = y, x + y
                pos += len(needed)
                matched = True
            if matched and pos == n:
                return True
    return False
