def shortest_palindrome(s):
    # The separator is not a letter, so no match can run across the join.
    t = s + "#" + s[::-1]
    fail = [0] * len(t)
    k = 0
    for i in range(1, len(t)):
        while k > 0 and t[i] != t[k]:
            k = fail[k - 1]
        if t[i] == t[k]:
            k += 1
        fail[i] = k
    # k letters of s form a palindrome at the front; mirror the leftover tail onto the front.
    return s[k:][::-1] + s
