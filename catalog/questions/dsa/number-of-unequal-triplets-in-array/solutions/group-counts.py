def unequal_triplets(nums: list[int]) -> int:
    count = {}
    for value in nums:
        size = count.get(value, 0) + 1
        count[value] = size
    one = two = three = 0
    for value, c in count.items():
        # Update the largest first so each value is used at most once.
        new_triples = two * c
        three += new_triples
        new_pairs = one * c
        two += new_pairs
        one += c
    return three
