def count_distinct_substrings(password: str, k: int) -> int:
    seen = set()
    for i in range(len(password) - k + 1):
        seen.add(password[i:i + k])
    return len(seen)
