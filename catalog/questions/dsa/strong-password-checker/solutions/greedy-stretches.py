def strong_password_checker(password: str) -> int:
    n = len(password)
    kinds = [any(c.islower() for c in password), any(c.isupper() for c in password), any(c.isdigit() for c in password)]
    missing = 3 - sum(kinds)
    stretches = []  # lengths of runs of three or more equal characters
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
    replace = sum(L // 3 for L in stretches)  # replacements the stretches need
    if n <= 20:
        return max(missing, replace)
    extra = n - 20  # deletions the length forces
    # A deletion can shorten a stretch so that it needs one fewer replacement. The cheapest of these come first:
    # 1 deletion when the length leaves remainder 0, 2 when it leaves remainder 1, 3 otherwise.
    for remainder, cost in ((0, 1), (1, 2), (2, 3)):
        for idx, L in enumerate(stretches):
            if L % 3 == remainder and extra >= cost:
                extra -= cost
                stretches[idx] = L - cost
                replace -= 1
    # Once those are used up, every three more deletions save one more replacement.
    replace -= min(extra // 3, replace)
    return (n - 20) + max(missing, replace)
