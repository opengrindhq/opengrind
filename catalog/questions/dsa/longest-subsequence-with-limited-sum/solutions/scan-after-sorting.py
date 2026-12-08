def answer_queries(nums: list[int], queries: list[int]) -> list[int]:
    sorted_nums = sorted(nums)
    ans = []
    for q in queries:
        total = 0
        count = 0
        for x in sorted_nums:
            if total + x <= q:
                total += x
                count += 1
            else:
                break
        ans.append(count)
    return ans
