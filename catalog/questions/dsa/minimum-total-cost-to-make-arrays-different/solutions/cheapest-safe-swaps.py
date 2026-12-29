def minimum_total_cost(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    # Every matching index has to change, so its index is paid. Count which value the matches hold.
    counts: dict[int, int] = {}
    total = matches = 0
    common = most = 0
    for i in range(n):
        value = nums1[i]
        if value == nums2[i]:
            total += i
            matches += 1
            counts[value] = counts.get(value, 0) + 1
            if counts[value] > most:
                common, most = value, counts[value]
    # Each match holding the common value needs a place for it. The other matches are such places.
    others = matches - most
    needed = most - others
    if needed <= 0:
        return total
    # A helper gives another value away and takes the common one, so neither row may hold it there.
    for j in range(n):
        value = nums1[j]
        if value != nums2[j] and value != common and nums2[j] != common:
            total += j
            needed -= 1
            if needed == 0:
                return total
    return -1
