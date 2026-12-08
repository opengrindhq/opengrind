def count_binary_substrings(s: str) -> int:
    # Wrong on purpose: every two blocks are paired, not only neighbours.
    blocks = []
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        blocks.append(j - i)
        i = j
    total = 0
    for a in range(len(blocks)):
        for b in range(a + 1, len(blocks)):
            total += min(blocks[a], blocks[b])
    return total
