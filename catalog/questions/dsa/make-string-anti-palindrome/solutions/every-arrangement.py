def next_arrangement(letters):
    # The next arrangement in alphabetical order, or None after the last one.
    i = len(letters) - 2
    while i >= 0 and letters[i] >= letters[i + 1]:
        i -= 1
    if i < 0:
        return None
    j = len(letters) - 1
    while letters[j] <= letters[i]:
        j -= 1
    letters = letters[:]
    letters[i], letters[j] = letters[j], letters[i]
    return letters[:i + 1] + letters[i + 1:][::-1]


def make_anti_palindrome(s: str) -> str:
    m = len(s) // 2
    letters = sorted(s)
    while letters is not None:
        front = letters[:m]
        back = letters[::-1][:m]  # back[i] faces front[i]
        clash = -1
        for i in range(m):
            if front[i] == back[i]:
                clash = i
                break
        if clash == -1:
            return "".join(letters)
        letters = next_arrangement(letters)
    return "-1"
