def capitalize_title(title):
    # Wrong on purpose: every word gets the long-word rule, short or not.
    return " ".join(w[0].upper() + w[1:].lower() for w in title.split(" "))
