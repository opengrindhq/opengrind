def lru_page_faults(pages: list[int], capacity: int) -> int:
    # Wrong on purpose: evicts the page that arrived first and ignores hits.
    memory = []
    faults = 0
    for page in pages:
        if page not in memory:
            faults += 1
            if len(memory) == capacity:
                memory.pop(0)
            memory.append(page)
    return faults
