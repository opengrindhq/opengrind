def next_greatest_letter(letters: list[str], target: str) -> str:
    # Wrong on purpose: no wrap-around, so a target at or past the last letter reads past the end.
    low, high = 0, len(letters)
    while low < high:
        mid = (low + high) // 2
        if letters[mid] <= target:
            low = mid + 1
        else:
            high = mid
    return letters[low]
