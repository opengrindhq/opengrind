def answer_queries(nums: list[int], queries: list[int]) -> list[int]:
    ans = []
    for q in queries:
        total = 0
        count = 0
        for x in nums:
            if total + x <= q:
                total += x
                count += 1
            else:
                break
        ans.append(count)
    return ans
