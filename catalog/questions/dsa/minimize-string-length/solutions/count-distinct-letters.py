def minimized_string_length(s: str) -> int:
    # Each letter can be cut to one copy, and that last copy can never be deleted.
    return len(set(s))
