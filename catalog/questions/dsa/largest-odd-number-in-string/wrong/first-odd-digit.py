def largest_odd_number(num: str) -> str:
    # Wrong on purpose: cuts after the first odd digit from the left.
    for i in range(len(num)):
        if int(num[i]) % 2 == 1:
            return num[: i + 1]
    return ""
