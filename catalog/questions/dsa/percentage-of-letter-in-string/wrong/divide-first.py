def percentage_letter(s, letter):
    # Wrong on purpose: the whole-number division runs before the multiply, so shares under 100 are lost.
    return s.count(letter) // len(s) * 100
