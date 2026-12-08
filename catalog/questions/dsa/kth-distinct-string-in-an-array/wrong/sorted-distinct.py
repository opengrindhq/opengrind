def kth_distinct(arr: list[str], k: int) -> str:
    # Wrong on purpose: the distinct strings are put in alphabetical order, not in array order.
    counts = {}
    for word in arr:
        counts[word] = counts.get(word, 0) + 1
    distinct = sorted(word for word in counts if counts[word] == 1)
    return distinct[k - 1] if k <= len(distinct) else ""
