def punishment_number(n):
    total = 0
    for i in range(1, n + 1):
        if splits_to(str(i * i), i):
            total += i * i
    return total


def splits_to(digits, target):
    # Bit k of the mask says whether to cut after digit k; the last digit always ends a piece.
    for mask in range(1 << (len(digits) - 1)):
        added = 0
        piece = ""
        for k, digit in enumerate(digits):
            piece += digit
            if k == len(digits) - 1 or (mask >> k) & 1:
                added += int(piece)
                piece = ""
        if added == target:
            return True
    return False
