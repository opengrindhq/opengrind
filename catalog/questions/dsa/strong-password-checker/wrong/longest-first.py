def strong_password_checker(password: str) -> int:
    # Wrong on purpose: forced deletions always shorten the longest stretch.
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
    if n <= 20:
        return max(missing, sum(L // 3 for L in stretches))
    extra = n - 20
    for _ in range(extra):
        if stretches:
            k = stretches.index(max(stretches))
            stretches[k] -= 1
    replace = sum(L // 3 for L in stretches if L >= 3)
    return extra + max(missing, replace)
