def make_anti_palindrome(s: str) -> str:
    m = len(s) // 2
    count = {c: 0 for c in sorted(set(s))}
    for c in s:
        count[c] += 1
    if max(count.values(), default=0) > m:
        return "-1"
    letters = sorted(s)
    front = letters[:m]
    left_over = dict(count)          # letters still to place in the back
    facing = {c: 0 for c in count}   # open pairs with this letter in front
    for c in front:
        left_over[c] -= 1
        facing[c] += 1
    back = [""] * m                  # back[p] faces front[p], so the back reads from p = m - 1 down
    for p in range(m - 1, -1, -1):
        mirror = front[p]
        # After this pair, p pairs are open. A letter that needs more than p of them has to go here.
        must_go = [c for c in count if left_over[c] + facing[c] > p]
        for letter in count:
            if left_over[letter] == 0 or letter == mirror:
                continue
            if all(c == letter or c == mirror for c in must_go):
                back[p] = letter
                left_over[letter] -= 1
                facing[mirror] -= 1
                break
    return "".join(front) + "".join(reversed(back))
