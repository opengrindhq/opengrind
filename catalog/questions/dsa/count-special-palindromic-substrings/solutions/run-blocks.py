def count_special_palindromes(s: str) -> int:
    chars = []  # the letter of each block
    lens = []  # the length of each block
    for c in s:
        if chars and chars[-1] == c:
            lens[-1] += 1
        else:
            chars.append(c)
            lens.append(1)
    same = 0  # substrings of one repeated letter
    # Pick a start and a later end inside one block.
    for k in range(len(lens)):
        own = lens[k] * (lens[k] - 1) // 2
        same += own
    total = same
    # A different middle letter must be a block of one.
    for j in range(1, len(lens) - 1):
        before = j - 1
        after = j + 1
        grow = 0
        if lens[j] == 1 and chars[before] == chars[after]:
            grow = min(lens[before], lens[after])
        total += grow
    return total
