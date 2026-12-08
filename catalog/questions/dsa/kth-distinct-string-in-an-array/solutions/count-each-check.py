def kth_distinct(arr: list[str], k: int) -> str:
    found = 0
    for word in arr:
        if arr.count(word) == 1:
            found += 1
            if found == k:
                return word
    return ""
