def minimized_string_length(s: str) -> int:
    seen = set()
    for letter in s:
        # Each letter can be cut to one copy, and that last copy can never be deleted.
        # A set keeps one of each, so adding a repeat changes nothing.
        seen.add(letter)
    return len(seen)
