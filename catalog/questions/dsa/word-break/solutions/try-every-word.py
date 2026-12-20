def word_break(s, word_dict):
    def can_split(start):
        # Can the letters from start to the end be cut into words?
        if start == len(s):
            return True  # nothing is left: the cut is finished
        for word in word_dict:
            if s.startswith(word, start) and can_split(start + len(word)):
                return True
        return False

    return can_split(0)
