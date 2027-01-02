MOD = 10**9 + 7


def min_wasted_space(packages: list[int], boxes: list[list[int]]) -> int:
    best = None
    for sizes in boxes:
        waste = 0
        for size in packages:
            chosen = None  # the smallest box of this supplier that holds the package
            for box in sizes:
                if box >= size and (chosen is None or box < chosen):
                    chosen = box
            if chosen is None:
                waste = None  # no box holds this package, so the supplier is out
                break
            gap = chosen - size
            waste += gap
        if waste is not None and (best is None or waste < best):
            best = waste
    return -1 if best is None else best % MOD
