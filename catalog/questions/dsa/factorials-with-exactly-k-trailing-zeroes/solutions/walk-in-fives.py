def preimage_size_f_z_f(k: int) -> int:
    x = 0
    zeroes = 0  # 0! to 4! end in no zeroes
    while zeroes < k:
        x += 5  # the numbers in between bring no five
        rest = x
        fives = 0
        while rest % 5 == 0:
            rest //= 5
            fives += 1
        zeroes += fives
    return 5 if zeroes == k else 0
