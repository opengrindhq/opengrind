def strong_password_checker_ii(password):
    # Wrong on purpose: anything that is not a letter or a digit is taken as special, even a symbol outside the list.
    if len(password) < 8:
        return False
    has_lower = any(c.islower() for c in password)
    has_upper = any(c.isupper() for c in password)
    has_digit = any(c.isdigit() for c in password)
    has_special = any(not c.isalnum() for c in password)
    if not (has_lower and has_upper and has_digit and has_special):
        return False
    for i in range(1, len(password)):
        if password[i] == password[i - 1]:
            return False
    return True
