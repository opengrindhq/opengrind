MOD = 10**9 + 7


def length_after_transformations(s, t, nums):
    # counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
    counts = [s.count(chr(97 + c)) for c in range(26)]
    for step in range(1, t + 1):
        before, counts = counts, [0] * 26
        letters = [c for c in range(26) if before[c] > 0]
        for letter in letters:
            # Every copy of this letter adds one to each of its next nums[letter] letters.
            for k in range(1, nums[letter] + 1):
                counts[(letter + k) % 26] = (counts[(letter + k) % 26] + before[letter]) % MOD
    return sum(counts) % MOD
