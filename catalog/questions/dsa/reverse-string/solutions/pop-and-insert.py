def reverse_string(s):
    for i in range(1, len(s)):
        s.insert(0, s.pop(i))
