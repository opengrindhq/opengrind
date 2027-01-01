def kth_character(k: int) -> str:
    # Wrong on purpose: shifts once for every operation, even when the letter stays in the first half.
    size = 1
    operations = 0
    while size < k:
        size *= 2
        operations += 1
    return chr(ord("a") + operations % 26)
