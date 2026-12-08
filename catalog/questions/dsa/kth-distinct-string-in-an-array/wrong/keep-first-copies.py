def kth_distinct(arr: list[str], k: int) -> str:
    # Wrong on purpose: keeps the first copy of every string, including the ones that repeat.
    unique = []
    for word in arr:
        if word not in unique:
            unique.append(word)
    return unique[k - 1] if k <= len(unique) else ""
