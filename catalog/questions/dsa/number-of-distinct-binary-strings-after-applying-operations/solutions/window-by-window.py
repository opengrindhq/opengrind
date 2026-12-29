def flip(text: str, start: int, k: int) -> str:
    window = text[start:start + k]
    opposite = "".join("1" if letter == "0" else "0" for letter in window)
    return text[:start] + opposite + text[start + k:]


def count_reachable(s: str, k: int) -> int:
    MOD = 10**9 + 7
    windows = len(s) - k + 1
    reached = [s]
    for start in range(windows):
        # Later windows never touch the letter at `start`, so no flipped string is in the list already.
        flipped = [flip(text, start, k) for text in reached]
        reached = reached + flipped
    return len(reached) % MOD
