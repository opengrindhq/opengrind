def count_rearrangeable(text: str) -> int:
    counts = {0: 1}  # how many times each set of odd letters came up; the empty start counts once
    mask = 0  # one bit per letter: 1 when its count so far is odd
    total = 0
    for ch in text:
        mask ^= 1 << (ord(ch) - ord("a"))
        same = counts.get(mask, 0)  # starts that leave no odd letter
        one_apart = 0  # starts that leave exactly one odd letter
        for bit in range(26):
            one_apart += counts.get(mask ^ (1 << bit), 0)
        total += same + one_apart
        counts[mask] = same + 1
    return total
