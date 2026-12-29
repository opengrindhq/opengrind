def is_substring_present(s: str) -> bool:
    backward = s[::-1]
    pieces = [s[i:i + 2] for i in range(len(s) - 1)]
    others = [backward[j:j + 2] for j in range(len(backward) - 1)]
    for i in range(len(pieces)):
        for j in range(len(others)):
            if pieces[i] == others[j]:
                return True
    return False
