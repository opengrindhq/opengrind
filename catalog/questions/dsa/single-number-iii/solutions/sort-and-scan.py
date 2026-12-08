def single_number(nums: list[int]) -> list[int]:
    s = sorted(nums)
    out = []
    i = 0
    while i < len(s):
        if i + 1 < len(s) and s[i] == s[i + 1]:
            i += 2
        else:
            out.append(s[i])
            i += 1
    return out
