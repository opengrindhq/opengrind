def capitalize_title(title):
    # Wrong on purpose: every word gets the long-word rule, short or not.
    return " ".join(word[0].upper() + word[1:].lower() for word in title.split(" "))
