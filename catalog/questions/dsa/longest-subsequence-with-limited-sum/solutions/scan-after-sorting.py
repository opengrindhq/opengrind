def answer_queries(nums: list[int], queries: list[int]) -> list[int]:
    ordered = sorted(nums)
    lengths = []
    for limit in queries:
        total = 0
        count = 0
        for x in ordered:
            next_total = total + x
            if next_total <= limit:
                total = next_total
                count += 1
            else:
                break  # every number after x is at least as large, so none of them fits
        lengths.append(count)
    return lengths
