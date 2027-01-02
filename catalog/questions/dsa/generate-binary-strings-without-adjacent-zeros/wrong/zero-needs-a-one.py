def valid_strings(n):
    # Wrong on purpose: a zero needs a one before it, so no string may start with a zero.
    result = []

    def extend(prefix):
        if len(prefix) == n:
            result.append(prefix)
            return
        extend(prefix + "1")
        if prefix and prefix[-1] == "1":
            extend(prefix + "0")

    extend("")
    return result
