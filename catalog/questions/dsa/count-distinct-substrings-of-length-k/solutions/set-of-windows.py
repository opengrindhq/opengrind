def count_distinct_substrings(password: str, k: int) -> int:
    seen = set()
    for i in range(len(password) - k + 1):
        end = i + k
        piece = password[i:end]
        seen.add(piece)
    return len(seen)
