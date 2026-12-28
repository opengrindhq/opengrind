def count_texts(pressed_keys: str) -> int:
    MOD = 10**9 + 7
    n = len(pressed_keys)

    def ways(start: int) -> int:
        # The messages that the presses from start to the end can spell.
        if start == n:
            return 1  # nothing is left: the message is finished, which is one way
        longest = 4 if pressed_keys[start] in "79" else 3
        total = 0
        for length in range(1, longest + 1):
            end = start + length
            if end > n or pressed_keys[end - 1] != pressed_keys[start]:
                break  # no more presses of this key
            letter = pressed_keys[start:end]  # the presses that make the first letter
            rest = ways(end)  # the messages the presses after it can spell
            total += rest
        count = total % MOD
        return count

    return ways(0)
