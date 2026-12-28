def is_solvable(words, result):
    weight = {}
    leading = set()
    for word in words:
        if len(word) > 1:
            leading.add(word[0])
        place = 1
        for k in range(len(word) - 1, -1, -1):
            ch = word[k]
            weight[ch] = weight.get(ch, 0) + place
            place *= 10
    if len(result) > 1:
        leading.add(result[0])
    unit = 1
    for k in range(len(result) - 1, -1, -1):
        ch = result[k]
        weight[ch] = weight.get(ch, 0) - unit
        unit *= 10
    letters = sorted(weight, key=lambda ch: -abs(weight[ch]))
    if len(letters) > 10:
        return False
    coef = [weight[ch] for ch in letters]
    size = [abs(w) for w in coef]
    bound = [0] * (len(letters) + 1)
    for i in range(len(letters) - 1, -1, -1):
        bound[i] = bound[i + 1] + 9 * size[i]
    used = [False] * 10

    def assign(i, total):
        reach = bound[i]
        if i == len(letters):
            return total == 0
        if abs(total) > reach:
            return False
        letter = letters[i]
        for digit in range(10):
            if used[digit] or (digit == 0 and letter in leading):
                continue
            used[digit] = True
            add = coef[i] * digit
            if assign(i + 1, total + add):
                return True
            used[digit] = False
        return False

    return assign(0, 0)
