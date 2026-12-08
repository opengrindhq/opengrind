def kth_distinct(arr: list[str], k: int) -> str:
    counts = {}
    for word in arr:
        counts[word] = counts.get(word, 0) + 1
    found = 0
    for word in arr:
        if counts[word] == 1:
            found += 1
            if found == k:
                return word
    return ""
