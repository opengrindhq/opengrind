def min_repair_cost(s: str, t: str) -> int:
    n = len(s)
    s_vowel = [letter in "aeiou" for letter in s]
    t_vowel = [letter in "aeiou" for letter in t]
    repaired = list(s)
    cost = [-1] * n  # cost[i]: what replacing s[i] costs, -1 while it waits for a partner
    used = [False] * n  # used[j]: a letter of s already turns into t[j]
    total = 0
    for price in range(3):  # equal letters, then a vowel with a consonant, then the rest
        waiting = [i for i in range(n) if cost[i] == -1]
        for i in waiting:
            partner = -1
            for j in range(n):
                if used[j]:
                    continue
                pair_cost = 0 if s[i] == t[j] else 1 if s_vowel[i] != t_vowel[j] else 2
                if pair_cost == price:
                    partner = j
                    break
            if partner >= 0:
                used[partner] = True
                repaired[i] = t[partner]
                cost[i] = price
                total += price
    return total
