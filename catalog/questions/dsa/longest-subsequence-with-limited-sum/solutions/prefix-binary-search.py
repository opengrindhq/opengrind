from bisect import bisect_right


def answer_queries(nums: list[int], queries: list[int]) -> list[int]:
    sorted_nums = sorted(nums)
    pref = []
    total = 0
    for x in sorted_nums:
        total += x
        pref.append(total)
    return [bisect_right(pref, q) for q in queries]
