"""Answers are random, so this checks what must hold for any correct solution: every answer is a whole
number from 1 to 10, one per call; and on a long run (50,000 calls or more) each value comes up about a tenth
of the time (within 6% of its share)."""


def check(args, expected, actual):
    answers = [v for v in actual if v is not None]
    if len(answers) != args["calls"].count("rand10"):
        return False
    if any(type(v) is not int or not 1 <= v <= 10 for v in answers):
        return False
    n = len(answers)
    if n >= 50_000:
        share = n / 10
        for value in range(1, 11):
            if abs(answers.count(value) - share) > 0.06 * share:
                return False
    return True
