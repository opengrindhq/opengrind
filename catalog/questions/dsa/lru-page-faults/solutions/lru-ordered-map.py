from collections import OrderedDict


def lru_page_faults(pages: list[int], capacity: int) -> int:
    memory = OrderedDict()
    faults = 0
    for page in pages:
        if page in memory:
            memory.move_to_end(page)
        else:
            faults += 1
            if len(memory) == capacity:
                memory.popitem(last=False)
            memory[page] = True
    return faults
