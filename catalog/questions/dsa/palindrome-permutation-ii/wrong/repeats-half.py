def generate_palindromes(s):
    # Wrong on purpose: tries every copy of each letter as its own choice, so repeated letters repeat answers.
    odd = [ch for ch in set(s) if s.count(ch) % 2]
    if len(odd) > 1:
        return []
    middle = odd[0] if odd else ""
    pool = []
    for ch in sorted(set(s)):
        pool.extend(ch * (s.count(ch) // 2))
    result = []

    def walk(left, remaining):
        if not remaining:
            palindrome = left + middle + left[::-1]
            result.append(palindrome)
            return
        for i in range(len(remaining)):
            walk(left + remaining[i], remaining[:i] + remaining[i + 1:])

    walk("", "".join(pool))
    return result
