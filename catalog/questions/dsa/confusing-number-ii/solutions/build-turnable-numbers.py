def count_confusing_numbers(n: int) -> int:
    rotate = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    count = 0
    pending = [x for x in (1, 6, 8, 9) if x <= n]
    while pending:
        x = pending.pop()
        text = str(x)
        turned = int("".join(rotate[c] for c in reversed(text)))
        if turned != x:
            count += 1
        for d in (0, 1, 6, 8, 9):
            if x * 10 + d <= n:
                pending.append(x * 10 + d)
    return count
