def remove_duplicates(s, k):
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    while True:
        for c in alphabet:
            idx = s.find(c * k)
            if idx != -1:
                s = s[:idx] + s[idx + k:]
                break
        else:
            return s
