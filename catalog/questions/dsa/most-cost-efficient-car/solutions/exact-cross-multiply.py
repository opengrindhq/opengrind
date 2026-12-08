def most_cost_efficient_car(petrol: list[int], diesel: list[int]) -> int:
    pa, ma, ka, fa, da = petrol
    pb, mb, kb, fb, db = diesel
    # Each total is multiplied by its own kilometres per litre, so every number stays whole.
    total_a = (pa + 6 * ma) * ka + 6 * da * fa
    total_b = (pb + 6 * mb) * kb + 6 * db * fb
    # Comparing total_a / ka with total_b / kb, multiplied out to avoid division.
    left = total_a * kb
    right = total_b * ka
    if left < right:
        return 0
    if left > right:
        return 1
    return -1
