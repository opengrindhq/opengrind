def copy_bytes(src: list[int], dst: list[int]) -> int:
    i, j = 0, 0
    avail = src[0]
    room = dst[0]
    copied = 0
    while i < len(src) and j < len(dst):
        step = min(avail, room)
        copied += step
        avail -= step
        room -= step
        if avail == 0:
            i += 1
            if i < len(src):
                avail = src[i]
        if room == 0:
            j += 1
            if j < len(dst):
                room = dst[j]
    return copied
