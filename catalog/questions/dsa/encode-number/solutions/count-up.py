def encode_number(num: int) -> str:
    bits = [1]  # the number 1 in binary
    for value in range(2, num + 2):
        # Add one: the 1s at the end turn to 0, and the digit before them turns to 1.
        place = len(bits) - 1
        while place >= 0 and bits[place] == 1:
            bits[place] = 0
            place -= 1
        if place >= 0:
            bits[place] = 1
        else:
            bits.insert(0, 1)  # every digit was 1, so the number grows by a digit
    return "".join(str(bit) for bit in bits[1:])
