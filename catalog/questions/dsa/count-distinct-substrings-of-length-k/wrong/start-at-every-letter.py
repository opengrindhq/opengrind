def count_distinct_substrings(password: str, k: int) -> int:
    # Wrong on purpose: starts at the last letters too, where fewer than k letters are left.
    seen = set()
    for i in range(len(password)):
        seen.add(password[i:i + k])
    return len(seen)
