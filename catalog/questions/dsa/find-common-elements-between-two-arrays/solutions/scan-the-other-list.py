def scan(values: list[int], wanted: int) -> int:
    for position, value in enumerate(values):
        if value == wanted:
            return position
    return len(values)  # not there: every value was compared


def find_intersection_values(nums1: list[int], nums2: list[int]) -> list[int]:
    answer1 = answer2 = 0
    for x in nums1:
        stop2 = scan(nums2, x)
        if stop2 < len(nums2):
            answer1 += 1
    for y in nums2:
        stop1 = scan(nums1, y)
        if stop1 < len(nums1):
            answer2 += 1
    return [answer1, answer2]
