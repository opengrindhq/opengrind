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
    replace = 0  # replacements the stretches need
    for idx, L in enumerate(stretches):
        breaks = L // 3  # every third character of the stretch
        replace += breaks
    if n <= 20:
        return max(missing, replace)
    forced = n - 20  # deletions the length forces
    extra = forced  # the ones not spent yet
    # Every replacement saved is worth the same, so pay for the cheapest ones first.
    for cost in (1, 2, 3):
        for idx, L in enumerate(stretches):
            need = L % 3 + 1  # deletions that take its last replacement away
            if need == cost and extra >= cost:
                extra -= cost
                stretches[idx] = L - cost
                replace -= 1
    # Once those are used up, every three more deletions save one more replacement.
    replace -= min(extra // 3, replace)
    return forced + max(missing, replace)
