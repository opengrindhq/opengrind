def strong_password_checker(password: str) -> int:
    # Wrong on purpose: every forced deletion is assumed to cut one replacement, whatever the stretch lengths are.
    n = len(password)
    kinds = [any(c.islower() for c in password), any(c.isupper() for c in password), any(c.isdigit() for c in password)]
    missing = 3 - sum(kinds)
    stretches = []
    i = 0
    while i < n:
        j = i
        while j < n and password[j] == password[i]:
            j += 1
        if j - i >= 3:
            stretches.append(j - i)
        i = j
    if n < 6:
        return max(6 - n, missing)
    replace = sum(L // 3 for L in stretches)
    if n <= 20:
        return max(missing, replace)
    extra = n - 20
    return extra + max(missing, max(0, replace - extra))
