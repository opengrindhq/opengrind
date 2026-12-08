def minimum_time_to_initial_state(word, k):
    # Wrong on purpose: answers with the seconds needed to drop the whole word, and never checks what is left at the front.
    return -(-len(word) // k)
