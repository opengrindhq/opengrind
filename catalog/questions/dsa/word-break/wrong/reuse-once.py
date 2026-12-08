def word_break(s, word_dict):
    # Wrong on purpose: each word may be used only once, so a used word is taken out of the list.
    def can_split(start, left):
        if start == len(s):
            return True
        for k, word in enumerate(left):
            if s.startswith(word, start) and can_split(start + len(word), left[:k] + left[k + 1:]):
                return True
        return False
    return can_split(0, list(word_dict))
