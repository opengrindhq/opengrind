def copy_bytes(src: list[int], dst: list[int]) -> int:
    # Wrong on purpose: pairs segments by index and ignores leftover bytes and room.
    copied = 0
    for size, space in zip(src, dst):
        moved = min(size, space)
        copied += moved
    return copied
