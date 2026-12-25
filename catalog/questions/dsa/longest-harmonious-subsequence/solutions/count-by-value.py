def find_l_h_s(nums: list[int]) -> int:
    counts = {}
    for x in nums:
        copies = counts.get(x, 0) + 1
        counts[x] = copies
    best = 0
    for value, copies in counts.items():
        partner = value + 1
        length = 0
        if partner in counts:
            partner_copies = counts[partner]
            length = copies + partner_copies
        best = max(best, length)
    return best
