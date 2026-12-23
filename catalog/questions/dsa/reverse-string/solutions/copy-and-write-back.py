def reverse_string(s):
    backwards = s[::-1]
    for i in range(len(s)):
        s[i] = backwards[i]
