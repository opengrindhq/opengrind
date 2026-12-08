def reverse_string(s):
    # Wrong on purpose: the reversed copy is bound to a new name, so the caller's list does not change.
    s = s[::-1]
