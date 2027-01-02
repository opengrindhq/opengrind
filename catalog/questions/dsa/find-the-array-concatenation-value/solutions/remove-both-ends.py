def find_the_array_conc_val(nums: list[int]) -> int:
    rest = list(nums)
    total = 0
    while rest:
        back = str(rest.pop()) if len(rest) > 1 else ""
        front = str(rest.pop(0))  # every number behind it shifts one place
        joined = front + back
        total += int(joined)
    return total
