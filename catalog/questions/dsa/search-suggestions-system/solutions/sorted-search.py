def suggested_products(products: list[str], search_word: str) -> list[list[str]]:
    ordered = sorted(products)
    answer = []
    for end in range(1, len(search_word) + 1):
        prefix = search_word[:end]
        start = lower_bound(ordered, prefix)
        found = []
        i = start
        while i < len(ordered) and len(found) < 3 and ordered[i].startswith(prefix):
            found.append(ordered[i])
            i += 1
        answer.append(found)
    return answer


def lower_bound(items: list[str], key: str) -> int:
    lo, hi = 0, len(items)
    while lo < hi:
        mid = (lo + hi) // 2
        value = items[mid]
        if value < key:
            lo = mid + 1  # mid and every name before it are smaller than key
        else:
            hi = mid  # mid and every name after it are not smaller
    return lo
