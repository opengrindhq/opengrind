def length_after_transformations(s: str, t: int) -> int:
    MOD = 10**9 + 7
    # ways[i]: how many letters one z has become after i steps.
    ways = [0] * (t + 1)
    ways[0] = 1
    for i in range(1, t + 1):
        if i <= 25:
            # The z has split into a and b, and neither has had time to split again.
            ways[i] = 2
        else:
            # The a is a z again after 26 steps in all, the b after 25.
            left_a = i - 26
            left_b = i - 25
            from_a = ways[left_a]
            from_b = ways[left_b]
            made = (from_a + from_b) % MOD
            ways[i] = made

    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord("a")] += 1

    total = 0
    for c in range(26):
        count = counts[c]
        if count == 0:
            continue
        letter = chr(ord("a") + c)
        steps_to_z = ord("z") - ord(letter)
        left = t - steps_to_z
        # A letter that never reaches z is still one letter.
        length = ways[left] if left >= 0 else 1
        added = count * length
        total = (total + added) % MOD
    return total
