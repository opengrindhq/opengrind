def divisibility_array(word, m):
    # Wrong on purpose: judges each prefix by its newest digit alone.
    return [1 if int(ch) % m == 0 else 0 for ch in word]
