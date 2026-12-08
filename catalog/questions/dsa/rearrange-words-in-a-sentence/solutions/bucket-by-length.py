def arrange_words(text: str) -> str:
    words = text.split()
    # Words go into the bucket for their length in reading order, so equal-length words keep their order.
    buckets = [[] for _ in range(max(len(w) for w in words) + 1)]
    for word in words:
        buckets[len(word)].append(word.lower())
    result = " ".join(word for bucket in buckets for word in bucket)
    return result[0].upper() + result[1:]
