def replace_words(dictionary, sentence):
    # Wrong on purpose: takes the longest matching root instead of the shortest.
    out = []
    for word in sentence.split(" "):
        best = None
        for root in dictionary:
            if word.startswith(root) and (best is None or len(root) > len(best)):
                best = root
        out.append(best if best is not None else word)
    return " ".join(out)
