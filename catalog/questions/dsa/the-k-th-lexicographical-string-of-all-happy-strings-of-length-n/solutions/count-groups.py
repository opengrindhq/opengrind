def get_happy_string(n: int, k: int) -> str:
    # Three choices for the first letter, then two at each later place.
    total = 3 * 2 ** (n - 1)
    if k > total:
        return ""
    skip = k - 1  # strings that come before the answer
    result = []
    prev = ""
    for remaining in range(n - 1, -1, -1):
        size = 2 ** remaining  # strings under each letter allowed here
        choices = [c for c in "abc" if c != prev]  # all three at the first place, two after it
        group = skip // size  # whole blocks to pass
        skip %= size  # what is left to skip inside the next block
        prev = choices[group]
        result.append(prev)
    return "".join(result)
