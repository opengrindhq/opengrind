def take_characters(s: str, k: int) -> int:
    # Wrong on purpose: at each step it takes a needed end whenever one is needed, and gives up otherwise.
    need = {"a": k, "b": k, "c": k}
    left, right = 0, len(s) - 1
    minutes = 0
    while left <= right and any(v > 0 for v in need.values()):
        if need[s[left]] > 0:
            need[s[left]] -= 1
            left += 1
        elif need[s[right]] > 0:
            need[s[right]] -= 1
            right -= 1
        else:
            break
        minutes += 1
    return minutes if all(v <= 0 for v in need.values()) else -1
