def second_highest(s):
    seen = []
    for ch in s:
        if ch.isdigit() and int(ch) not in seen:
            seen.append(int(ch))
    return seen[1] if len(seen) > 1 else -1
