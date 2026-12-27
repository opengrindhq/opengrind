def ip_to_cidr(start: str, n: int) -> list[str]:
    cur = 0
    for part in start.split('.'):
        cur = cur * 256 + int(part)
    out = []
    while n > 0:
        aligned = cur & -cur if cur else 1 << 32
        size = aligned
        while size > n:
            size //= 2
        k = size.bit_length() - 1
        out.append(f'{cur >> 24}.{(cur >> 16) & 255}.{(cur >> 8) & 255}.{cur & 255}/{32 - k}')
        cur += size
        n -= size
    return out
