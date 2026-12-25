def kth_distinct(arr: list[str], k: int) -> str:
    found = 0
    for word in arr:
        copies = arr.count(word)  # reads the whole array
        if copies == 1:
            found += 1
            if found == k:
                return word
    return ""
