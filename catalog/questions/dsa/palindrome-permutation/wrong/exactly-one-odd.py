def can_form_palindrome(s):
    # Wrong on purpose: demands exactly one unpaired letter.
    unpaired = set()
    for ch in s:
        if ch in unpaired:
            unpaired.remove(ch)
        else:
            unpaired.add(ch)
    return len(unpaired) == 1
