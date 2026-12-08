def replace_words(dictionary, sentence):
    # Wrong on purpose: takes the first root in the list, not the shortest one.
    out = []
    for word in sentence.split(" "):
        found = word
        for root in dictionary:
            if word.startswith(root):
                found = root
                break
        out.append(found)
    return " ".join(out)
