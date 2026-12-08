def check_valid_string(s: str) -> bool:
    # Wrong on purpose: every star is read as an open bracket.
    balance = 0
    for ch in s:
        balance += 1 if ch in "(*" else -1
        if balance < 0:
            return False
    return balance == 0
