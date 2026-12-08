def min_window(s: str, t: str) -> str:
    need = {}  # positive: letters still missing; negative: spare copies in the window
    for ch in t:
        need[ch] = need.get(ch, 0) + 1
    missing = len(t)
    best_start, best_len = 0, None
    left = 0
    for right, ch in enumerate(s):
        if need.get(ch, 0) > 0:
            missing -= 1
        need[ch] = need.get(ch, 0) - 1
        if missing == 0:
            # Drop spare letters from the left while the window still holds everything.
            while need[s[left]] < 0:
                need[s[left]] += 1
                left += 1
            if best_len is None or right - left + 1 < best_len:
                best_start, best_len = left, right - left + 1
            # Drop one needed letter, so the window is incomplete again.
            need[s[left]] += 1
            missing += 1
            left += 1
    return "" if best_len is None else s[best_start:best_start + best_len]
