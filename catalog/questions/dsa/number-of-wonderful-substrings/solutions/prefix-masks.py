def wonderful_substrings(word: str) -> int:
    seen = {0: 1}  # how many times each running set of odd letters came up; the empty start counts once
    mask = 0  # one bit per letter: 1 when its count so far is odd
    total = 0
    for ch in word:
        mask ^= 1 << (ord(ch) - ord("a"))
        same = seen.get(mask, 0)  # starts that leave no odd letter
        one_apart = 0  # starts that leave exactly one odd letter
        for bit in range(10):
            one_apart += seen.get(mask ^ (1 << bit), 0)
        total += same + one_apart
        seen[mask] = same + 1
    return total
