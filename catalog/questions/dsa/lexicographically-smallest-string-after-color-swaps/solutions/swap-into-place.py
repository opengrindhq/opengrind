def smallest_after_color_swaps(s: str, colors: str) -> str:
    letters = list(s)
    colour = [colors[ord(c) - ord('a')] for c in s]
    n = len(letters)
    for place in range(n):
        # The first letter after this place with a different colour.
        other = place + 1
        while other < n and colour[other] == colour[place]:
            other += 1
        pick = place
        if other < n and letters[other] < letters[place]:
            pick = other
        # Every letter it passes has the other colour, so each swap is allowed.
        at = pick
        while at > place:
            letters[at - 1], letters[at] = letters[at], letters[at - 1]
            colour[at - 1], colour[at] = colour[at], colour[at - 1]
            at -= 1
    return ''.join(letters)
