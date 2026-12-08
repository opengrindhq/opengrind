def crack_safe(n: int, k: int) -> str:
    # Wrong on purpose: keep adding the smallest digit that makes an unseen code, and never back up.
    s = "0" * n
    seen = {s}
    while True:
        for d in range(k):
            code = s[len(s) - (n - 1):] + str(d)
            if code not in seen:
                seen.add(code)
                s += str(d)
                break
        else:
            return s
