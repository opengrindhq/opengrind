def generate_parenthesis(n):
    result = []
    for mask in range(1 << (2 * n)):
        # Each bit of mask picks one character: 0 is an opening, 1 is a closing.
        current = "".join("(" if (mask >> i) & 1 == 0 else ")" for i in range(2 * n))
        balance = 0  # openings read so far, minus closings
        valid = True
        for at, ch in enumerate(current):
            balance += 1 if ch == "(" else -1
            if balance < 0:
                valid = False  # this closing has no opening before it
                break
        if valid and balance == 0:
            result.append(current)
    return result
