def valid_strings(n):
    # Wrong on purpose: for length one it returns only "1", as if a lone zero were not allowed to start.
    if n == 1:
        return ["1"]
    result = []

    def extend(prefix):
        if len(prefix) == n:
            result.append(prefix)
            return
        extend(prefix + "1")
        if not prefix or prefix[-1] == "1":
            extend(prefix + "0")

    extend("")
    return result
