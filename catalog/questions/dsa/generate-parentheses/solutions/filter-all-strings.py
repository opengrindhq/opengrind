def generate_parenthesis(n):
    result = []
    for mask in range(1 << (2 * n)):
        chars = ["(" if (mask >> i) & 1 == 0 else ")" for i in range(2 * n)]
        balance = 0
        valid = True
        for ch in chars:
            balance += 1 if ch == "(" else -1
            if balance < 0:
                valid = False
                break
        if valid and balance == 0:
            result.append("".join(chars))
    return result
