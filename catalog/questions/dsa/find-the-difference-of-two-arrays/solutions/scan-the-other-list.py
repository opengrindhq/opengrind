def scan(values: list[int], wanted: int) -> int:
    for position, value in enumerate(values):
        if value == wanted:
            return position
    return len(values)  # not there: every value was compared


def find_difference(nums1: list[int], nums2: list[int]) -> list[list[int]]:
    only1: list[int] = []
    only2: list[int] = []
    for x in nums1:
        stop2 = scan(nums2, x)
        if stop2 == len(nums2) and x not in only1:
            only1.append(x)
    for y in nums2:
        stop1 = scan(nums1, y)
        if stop1 == len(nums1) and y not in only2:
            only2.append(y)
    return [only1, only2]
