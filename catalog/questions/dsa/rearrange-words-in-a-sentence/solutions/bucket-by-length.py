def arrange_words(text: str) -> str:
    words = text.split()
    longest = max(len(w) for w in words)
    buckets = [[] for _ in range(longest + 1)]
    # Words go into the bucket for their length in reading order, so equal-length words keep their order.
    for word in words:
        length = len(word)
        lowered = word.lower()
        bucket = buckets[length]
        bucket.append(lowered)
    ordered = []
    for size in range(1, longest + 1):
        ordered.extend(buckets[size])
    sentence = " ".join(ordered)
    result = sentence[0].upper() + sentence[1:]
    return result
