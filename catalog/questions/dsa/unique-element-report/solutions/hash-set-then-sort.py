def distinct_report(nums: list[int]) -> list[int]:
    distinct = sorted(set(nums))
    return [len(distinct)] + distinct
