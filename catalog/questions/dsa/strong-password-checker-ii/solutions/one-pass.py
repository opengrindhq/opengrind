SPECIAL = set("!@#$%^&*()-+")


def strong_password_checker_ii(password: str) -> bool:
    if len(password) < 8:
        return False
    has_lower = False
    has_upper = False
    has_digit = False
    has_special = False
    for i in range(len(password)):
        c = password[i]
        if i > 0 and c == password[i - 1]:
            return False
        if c.islower():
            has_lower = True
        elif c.isupper():
            has_upper = True
        elif c.isdigit():
            has_digit = True
        elif c in SPECIAL:
            has_special = True
    return has_lower and has_upper and has_digit and has_special
