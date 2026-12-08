def capitalize_title(title):
    # Wrong on purpose: only one-letter words are treated as short.
    words = []
    for w in title.split(" "):
        if len(w) < 2:
            words.append(w.lower())
        else:
            words.append(w[0].upper() + w[1:].lower())
    return " ".join(words)
