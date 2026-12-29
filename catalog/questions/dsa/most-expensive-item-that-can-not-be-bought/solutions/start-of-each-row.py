def largest_unbuyable_price(first: int, second: int) -> int:
    starts = [0] * first
    for copies in range(1, first):
        price = copies * second
        row = price % first
        starts[row] = price
    return max(starts) - first
