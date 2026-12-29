def count_distinct_substrings(password: str, k: int) -> int:
    count = 0
    for i in range(len(password) - k + 1):
        end = i + k
        piece = password[i:end]
        twin = -1
        for j in range(i):
            if password[j:j + k] == piece:
                twin = j
                break
        if twin == -1:
            count += 1
    return count
