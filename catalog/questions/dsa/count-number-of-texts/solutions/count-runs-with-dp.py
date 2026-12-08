def count_texts(pressed_keys: str) -> int:
    MOD = 10**9 + 7
    n = len(pressed_keys)
    answer = 1
    i = 0
    while i < n:
        # One run of the same key. Runs of different keys never share a letter, so their counts multiply.
        j = i
        while j < n and pressed_keys[j] == pressed_keys[i]:
            j += 1
        longest = 4 if pressed_keys[i] in "79" else 3
        run = j - i
        # ways[t]: the ways to spell the first t presses of this run as whole letters.
        ways = [1] + [0] * run
        for t in range(1, run + 1):
            for length in range(1, min(longest, t) + 1):
                ways[t] += ways[t - length]
            ways[t] %= MOD
        answer = answer * ways[run] % MOD
        i = j
    return answer
