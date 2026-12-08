def word_break(s, word_dict):
    def can_split(start):
        if start == len(s):
            return True
        for word in word_dict:
            if s.startswith(word, start) and can_split(start + len(word)):
                return True
        return False
    return can_split(0)
