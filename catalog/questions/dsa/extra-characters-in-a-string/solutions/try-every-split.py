def min_extra_char(s, dictionary):
    words = set(dictionary)

    def fewest_from(i):
        # The fewest extra letters from position i to the end, trying every choice, with no saved answers.
        if i == len(s):
            return 0
        piece = s[i]  # leave this one letter over
        rest = fewest_from(i + 1)
        leave = rest + 1
        result = leave
        for end in range(i + 1, len(s) + 1):
            piece = s[i:end]  # or take a word that starts here
            if piece in words:
                take = fewest_from(end)
                result = min(result, take)
        return result

    answer = fewest_from(0)
    return answer
