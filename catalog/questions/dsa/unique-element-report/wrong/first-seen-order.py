def distinct_report(nums: list[int]) -> list[int]:
    # Wrong on purpose: keeps the order values first appear, and never sorts.
    distinct = list(dict.fromkeys(nums))
    return [len(distinct)] + distinct
