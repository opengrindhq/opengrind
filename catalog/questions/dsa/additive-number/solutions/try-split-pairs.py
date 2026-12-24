def is_additive_number(num: str) -> bool:
    n = len(num)
    for first_len in range(1, n):
        if num[0] == "0" and first_len > 1:
            break
        first = int(num[:first_len])
        for second_len in range(1, n - first_len):
            if num[first_len] == "0" and second_len > 1:
                break
            x, y = first, int(num[first_len:first_len + second_len])
            pos = first_len + second_len
            matched = False
            while pos < n:
                total = x + y
                needed = str(total)
                if not num.startswith(needed, pos):
                    break
                x, y = y, total
                pos += len(needed)
                matched = True
            if matched and pos == n:
                return True
    return False
