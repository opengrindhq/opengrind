def remove_trailing_zeros(num: str) -> str:
    end = len(num)
    while end > 1 and num[end - 1] == "0":
        end -= 1
    return num[:end]
