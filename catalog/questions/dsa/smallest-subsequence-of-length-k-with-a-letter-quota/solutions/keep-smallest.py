def smallest_subsequence(s: str, k: int, letter: str, repetition: int) -> str:
    n = len(s)
    # later[i] counts the copies of letter from position i to the end.
    later = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        later[i] = later[i + 1] + (s[i] == letter)
    kept: list[str] = []
    kept_letters = 0
    for i, c in enumerate(s):
        while kept and kept[-1] > c:
            top = kept[-1]
            # Dropping the top must still leave room to reach length k.
            if len(kept) - 1 + (n - i) < k:
                break
            # Dropping a copy of letter must still leave enough copies to meet the quota.
            if top == letter and kept_letters - 1 + later[i] < repetition:
                break
            if top == letter:
                kept_letters -= 1
            kept.pop()
        if len(kept) < k:
            if c == letter:
                kept.append(c)
                kept_letters += 1
            elif k - len(kept) - 1 >= repetition - kept_letters:
                # Keep room for the copies of letter still owed.
                kept.append(c)
    return "".join(kept)
