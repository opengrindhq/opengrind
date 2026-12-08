def copy_bytes(src: list[int], dst: list[int]) -> int:
    # Wrong on purpose: pairs segments by index and ignores leftover bytes and room.
    return sum(min(a, b) for a, b in zip(src, dst))
