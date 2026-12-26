def capitalize_title(title):
    words = title.split(" ")
    fixed = []
    for word in words:
        if len(word) <= 2:
            changed = word.lower()
        else:
            changed = word[0].upper() + word[1:].lower()
        fixed.append(changed)
    return " ".join(fixed)
