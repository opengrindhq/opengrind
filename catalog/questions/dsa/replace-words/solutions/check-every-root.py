def replace_words(dictionary, sentence):
    words = sentence.split(" ")
    out = []
    for word in words:
        best = None
        for root in dictionary:
            if len(root) > len(word):
                continue
            matched = True
            for i in range(len(root)):
                if word[i] != root[i]:
                    matched = False
                    break
            if matched and (best is None or len(root) < len(best)):
                best = root
        out.append(best if best is not None else word)
    return " ".join(out)
