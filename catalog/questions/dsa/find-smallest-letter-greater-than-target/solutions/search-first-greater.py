def next_greatest_letter(letters: list[str], target: str) -> str:
    low, high = 0, len(letters)
    while low < high:
        mid = (low + high) // 2
        letter = letters[mid]
        if letter <= target:
            low = mid + 1
        else:
            high = mid
    # When low runs off the end, no letter is greater than the target, so wrap to the first one.
    return letters[low % len(letters)]
