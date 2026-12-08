def capitalize_title(title):
    fixed = []
    for word in title.split(" "):
        if len(word) <= 2:
            fixed.append(word.lower())
        else:
            fixed.append(word[0].upper() + word[1:].lower())
    return " ".join(fixed)
