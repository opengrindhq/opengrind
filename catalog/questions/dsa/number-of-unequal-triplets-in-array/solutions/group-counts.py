def unequal_triplets(nums: list[int]) -> int:
    count = {}
    for x in nums:
        count[x] = count.get(x, 0) + 1
    one = two = three = 0
    for c in count.values():
        # Update the largest first so each value is used at most once.
        three += two * c
        two += one * c
        one += c
    return three
