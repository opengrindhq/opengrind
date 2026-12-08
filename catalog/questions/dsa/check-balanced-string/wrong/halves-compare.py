def is_balanced(num: str) -> bool:
    # Wrong on purpose: compares the first half with the second half instead of the even and odd positions.
    half = len(num) // 2
    return sum(int(c) for c in num[:half]) == sum(int(c) for c in num[half:])
