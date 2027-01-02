def distinct_report(nums: list[int]) -> list[int]:
    seen = set()
    for x in nums:
        seen.add(x)  # a repeat changes nothing
    distinct = sorted(seen)
    count = len(distinct)
    report = [count] + distinct
    return report
