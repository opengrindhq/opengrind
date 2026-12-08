def check_string(s):
    for i in range(len(s)):
        for j in range(i + 1, len(s)):
            if s[i] == 'b' and s[j] == 'a':
                return False
    return True
