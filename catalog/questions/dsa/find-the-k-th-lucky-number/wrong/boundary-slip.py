def kth_lucky_number(k: int) -> str:
    # Wrong on purpose: the length test uses >= where it should use >.
    length = 1
    while k >= 2 ** length:
        k -= 2 ** length
        length += 1
    offset = k - 1
    digits = ''
    for i in range(length):
        digits = ('7' if offset >> i & 1 else '4') + digits
    return digits
