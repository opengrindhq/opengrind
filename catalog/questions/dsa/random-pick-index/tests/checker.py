"""Any index holding the target is a right answer, so each returned index is checked against the array itself.
Equal chances can't be seen in one call, so a long run of picks for one value is also checked: each matching
index must come up about its fair share of the time. A picker that always answers the same index fails this."""

from collections import Counter


def check(args, expected, actual):
    calls, inputs = args["calls"], args["inputs"]
    nums = inputs[0][0]
    if not isinstance(actual, list) or len(actual) != len(calls):
        return False
    picked = {}
    for name, given, got in zip(calls, inputs, actual):
        if name == "Solution":
            continue
        target = given[0]
        if isinstance(got, bool) or not isinstance(got, int) or not 0 <= got < len(nums) or nums[got] != target:
            return False
        picked.setdefault(target, []).append(got)
    for target, got in picked.items():
        if len(got) < 1000:
            continue
        counts = Counter(got)
        matches = [i for i, value in enumerate(nums) if value == target]
        share = 1 / len(matches)
        for i in matches:
            if abs(counts[i] / len(got) - share) > 0.05:
                return False
    return True
