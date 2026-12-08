def count_texts(pressed_keys: str) -> int:
    MOD = 10**9 + 7
    n = len(pressed_keys)

    def ways(start: int) -> int:
        # Count the messages for the keys from start to the end, trying every letter length here.
        if start == n:
            return 1
        longest = 4 if pressed_keys[start] in "79" else 3
        total = 0
        for length in range(1, longest + 1):
            end = start + length
            if end > n or pressed_keys[end - 1] != pressed_keys[start]:
                break
            total += ways(end)
        return total % MOD

    return ways(0)
