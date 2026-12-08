def valid_strings(n):
    result = []

    def extend(prefix):
        if len(prefix) == n:
            result.append(prefix)
            return
        extend(prefix + "1")
        # A zero may start the string or follow a one, never another zero.
        if not prefix or prefix[-1] == "1":
            extend(prefix + "0")

    extend("")
    return result
