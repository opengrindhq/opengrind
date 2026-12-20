def word_break(s, word_dict):
    known = {}  # start -> can the letters from start to the end be cut? False answers are kept too

    def can_split(start):
        if start == len(s):
            return True  # nothing is left: the cut is finished
        if start not in known:
            found = False
            for word in word_dict:
                if s.startswith(word, start) and can_split(start + len(word)):
                    found = True
                    break
            known[start] = found
        return known[start]

    return can_split(0)
