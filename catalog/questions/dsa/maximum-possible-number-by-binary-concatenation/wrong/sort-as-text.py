def max_good_number(nums: list[int]) -> int:
    # Wrong on purpose: sorts the binary forms as plain text instead of comparing the joined results.
    forms = sorted((format(x, "b") for x in nums), reverse=True)
    return int("".join(forms), 2)
