def kth_character(k: int) -> str:
    index = k - 1  # count places from 0
    size = 1
    while size < k:
        size *= 2  # the length of the finished word
    shifts = 0
    while size > 1:
        half = size // 2  # the last operation still in play copied this many letters
        if index >= half:
            index -= half  # go back to the letter this one was copied from
            shifts += 1
        size = half  # undo that operation
    return chr(ord("a") + shifts % 26)
