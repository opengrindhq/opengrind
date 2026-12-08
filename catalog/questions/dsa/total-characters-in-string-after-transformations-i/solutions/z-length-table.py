def length_after_transformations(s: str, t: int) -> int:
    MOD = 10**9 + 7
    # ways[i]: length of the string made from one z after i steps.
    ways = [1] * (t + 1)
    for i in range(1, t + 1):
        ways[i] = 2 if i <= 25 else (ways[i - 26] + ways[i - 25]) % MOD
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord("a")] += 1
    total = 0
    for c in range(26):
        steps_to_z = 25 - c
        # A letter needs steps_to_z steps to become z, then it behaves like a z for the rest.
        length = ways[t - steps_to_z] if t >= steps_to_z else 1
        total += counts[c] * length
    return total % MOD
