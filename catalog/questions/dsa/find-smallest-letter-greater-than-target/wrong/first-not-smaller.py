def next_greatest_letter(letters: list[str], target: str) -> str:
    # Wrong on purpose: stops at the first letter that is not smaller than the target, so it can return the target.
    low, high = 0, len(letters)
    while low < high:
        mid = (low + high) // 2
        if letters[mid] < target:
            low = mid + 1
        else:
            high = mid
    return letters[low % len(letters)]
