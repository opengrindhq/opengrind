def min_time_to_restore(word: str, k: int) -> int:
    n = len(word)
    t = 1
    while True:
        shift = t * k
        # Once the removed letters cover the whole word, every letter can be replaced.
        if shift >= n:
            return t
        # Compare the letters that survive the shift with the start of the word, one letter at a time.
        same = True
        for i in range(n - shift):
            if word[shift + i] != word[i]:
                same = False
                break
        if same:
            return t
        t += 1
