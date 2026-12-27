def lru_page_faults(pages: list[int], capacity: int) -> int:
    last_used = {}  # page in memory -> position of its last request
    faults = 0
    for i, page in enumerate(pages):
        if page not in last_used:
            faults += 1
            if len(last_used) == capacity:
                oldest = min(last_used, key=last_used.get)
                del last_used[oldest]
        last_used[page] = i
    return faults
