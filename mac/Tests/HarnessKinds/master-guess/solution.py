def find_secret(words, master):
    for w in words:
        if master.guess(w) == len(w):
            return
