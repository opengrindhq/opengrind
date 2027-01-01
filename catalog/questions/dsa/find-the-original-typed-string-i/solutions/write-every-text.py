def possible_string_count(word):
    texts = [word]  # no mistake at all
    start = 0
    while start < len(word):
        end = start
        while end < len(word) and word[end] == word[start]:
            end += 1
        run = word[start:end]
        shorter = len(run) - 1  # at least one letter of the run was meant
        for cut in range(1, shorter + 1):
            texts.append(word[:start] + word[start + cut:])
        start = end
    return len(texts)
