SPECIAL = set("!@#$%^&*()-+")


def strong_password_checker_ii(password: str) -> bool:
    if len(password) < 8:
        return False
    has_lower = False
    has_upper = False
    has_digit = False
    has_special = False
    for c in password:
        if c.islower():
            has_lower = True
        elif c.isupper():
            has_upper = True
        elif c.isdigit():
            has_digit = True
        elif c in SPECIAL:
            has_special = True
    if not (has_lower and has_upper and has_digit and has_special):
        return False
    for i in range(1, len(password)):
        if password[i] == password[i - 1]:
            return False
    return True
