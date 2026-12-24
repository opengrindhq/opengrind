def frequency_sort(nums: list[int]) -> list[int]:
    count = {}
    for v in nums:
        copies = count.get(v, 0) + 1
        count[v] = copies

    def key(v):
        first = count[v]  # rarer values first
        second = -v  # on equal counts, the larger value has the smaller key
        return (first, second)

    ranked = sorted(nums, key=key)
    return ranked
