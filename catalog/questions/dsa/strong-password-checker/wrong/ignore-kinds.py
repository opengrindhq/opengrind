def strong_password_checker(password: str) -> int:
    # Wrong on purpose: the missing character kinds are never counted.
    n = len(password)
    stretches = []
    i = 0
    while i < n:
        j = i
        while j < n and password[j] == password[i]:
            j += 1
        if j - i >= 3:
            stretches.append(j - i)
        i = j
    replace = sum(L // 3 for L in stretches)
    if n < 6:
        return 6 - n
    if n <= 20:
        return replace
    extra = n - 20
    for remainder, cost in ((0, 1), (1, 2), (2, 3)):
        for idx, L in enumerate(stretches):
            if L % 3 == remainder and extra >= cost:
                extra -= cost
                stretches[idx] = L - cost
                replace -= 1
    replace -= min(extra // 3, replace)
    return (n - 20) + replace
