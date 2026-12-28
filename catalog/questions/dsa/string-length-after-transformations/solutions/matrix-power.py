MOD = 10**9 + 7


def length_after_transformations(s, t, nums):
    # counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
    counts = [s.count(chr(97 + c)) for c in range(26)]
    # table[c][d]: how many letters d one letter c turns into after `size` transformations.
    table = [[1 if 1 <= (d - c) % 26 <= nums[c] else 0 for d in range(26)] for c in range(26)]
    for bit in range(t.bit_length()):
        size = 1 << bit
        if bit > 0:
            # Twice as many transformations: half of them, then the other half.
            half = table
            table = [[sum(x * y for x, y in zip(row, column)) % MOD for column in zip(*half)] for row in half]
        needed = t & size
        if needed:
            before, counts = counts, [0] * 26
            letters = [c for c in range(26) if before[c] > 0]
            for letter in letters:
                many = before[letter]
                counts = [(count + many * each) % MOD for count, each in zip(counts, table[letter])]
    return sum(counts) % MOD
