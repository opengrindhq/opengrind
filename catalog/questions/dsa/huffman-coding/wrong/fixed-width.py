def huffman_codes(freqs: list[int]) -> list[str]:
    # Wrong on purpose: every symbol gets the same number of bits.
    n = len(freqs)
    width = max(1, (n - 1).bit_length())
    return [format(i, '0' + str(width) + 'b') for i in range(n)]
