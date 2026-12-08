def is_solvable(words, result):
    weight = {}
    leading = set()
    for word in words:
        if len(word) > 1:
            leading.add(word[0])
        place = 1
        for ch in reversed(word):
            weight[ch] = weight.get(ch, 0) + place
            place *= 10
    if len(result) > 1:
        leading.add(result[0])
    place = 1
    for ch in reversed(result):
        weight[ch] = weight.get(ch, 0) - place
        place *= 10
    letters = sorted(weight, key=lambda ch: -abs(weight[ch]))
    if len(letters) > 10:
        return False
    coef = [weight[ch] for ch in letters]
    bound = [0] * (len(letters) + 1)
    for i in range(len(letters) - 1, -1, -1):
        bound[i] = bound[i + 1] + 9 * abs(coef[i])
    used = [False] * 10

    def assign(i, total):
        if i == len(letters):
            return total == 0
        if abs(total) > bound[i]:
            return False
        for digit in range(10):
            if used[digit] or (digit == 0 and letters[i] in leading):
                continue
            used[digit] = True
            if assign(i + 1, total + coef[i] * digit):
                return True
            used[digit] = False
        return False

    return assign(0, 0)
