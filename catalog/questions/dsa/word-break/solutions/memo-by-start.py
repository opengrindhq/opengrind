def word_break(s, word_dict):
    known = {}

    def can_split(start):
        if start == len(s):
            return True
        if start not in known:
            known[start] = any(s.startswith(word, start) and can_split(start + len(word)) for word in word_dict)
        return known[start]

    return can_split(0)
