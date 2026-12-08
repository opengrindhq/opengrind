def min_extra_char(s, dictionary):
    words = set(dictionary)

    def fewest_from(i):
        # Try every way to continue from position i, with no saved answers.
        if i == len(s):
            return 0
        result = 1 + fewest_from(i + 1)
        for end in range(i + 1, len(s) + 1):
            if s[i:end] in words:
                result = min(result, fewest_from(end))
        return result

    return fewest_from(0)
