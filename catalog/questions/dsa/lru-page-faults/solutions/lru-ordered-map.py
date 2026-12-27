from collections import OrderedDict


def lru_page_faults(pages: list[int], capacity: int) -> int:
    memory = OrderedDict()  # unused longest first, just used last
    faults = 0
    for page in pages:
        if page in memory:
            memory.pop(page)  # take it out of its old place
        else:
            faults += 1
            if len(memory) == capacity:
                oldest, _ = memory.popitem(last=False)
        memory[page] = True  # just used, so it goes last
    return faults
