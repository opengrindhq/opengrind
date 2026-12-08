def count_texts(pressed_keys: str) -> int:
    # Wrong on purpose: every key is treated as having three letters.
    MOD = 10**9 + 7
    n = len(pressed_keys)
    answer = 1
    i = 0
    while i < n:
        j = i
        while j < n and pressed_keys[j] == pressed_keys[i]:
            j += 1
        run = j - i
        ways = [1] + [0] * run
        for t in range(1, run + 1):
            for length in range(1, min(3, t) + 1):
                ways[t] += ways[t - length]
            ways[t] %= MOD
        answer = answer * ways[run] % MOD
        i = j
    return answer
