def single_number(nums: list[int]) -> list[int]:
    s = sorted(nums)  # equal values now sit side by side
    out = []
    i = 0
    while i < len(s):
        value = s[i]
        if i + 1 < len(s) and s[i + 1] == value:
            i += 2  # a pair: skip both
        else:
            out.append(value)  # the next box differs, or there is none
            i += 1
    return out
