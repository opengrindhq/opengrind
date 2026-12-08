def largest_number(nums: list[int]) -> str:
    # Wrong on purpose: sorts the numbers by value, largest first.
    joined = "".join(str(n) for n in sorted(nums, reverse=True))
    return "0" if joined[0] == "0" else joined
