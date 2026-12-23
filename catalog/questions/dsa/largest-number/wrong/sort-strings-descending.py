def largest_number(nums: list[int]) -> str:
    # Wrong on purpose: sorts the digit strings alphabetically, largest first.
    parts = sorted((str(n) for n in nums), reverse=True)
    joined = ""
    for piece in parts:
        joined += piece
    return "0" if joined[0] == "0" else joined
