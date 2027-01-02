def distinct_report(nums: list[int]) -> list[int]:
    # Wrong on purpose: keeps the order values are first seen, and never sorts.
    seen = set()
    distinct = []
    for x in nums:
        if x not in seen:
            seen.add(x)
            distinct.append(x)
    count = len(distinct)
    report = [count] + distinct
    return report
