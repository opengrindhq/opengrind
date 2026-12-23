def reverse_string(s):
    for i in range(1, len(s)):
        ch = s.pop(i)
        s.insert(0, ch)  # every character before place i shifts one place right
