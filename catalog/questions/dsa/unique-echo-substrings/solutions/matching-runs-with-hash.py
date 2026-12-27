def distinct_echo_substrings(text: str) -> int:
    # Two prime moduli and a small base keep every product below 2^52, so the same code gives the same answers in each language.
    M1, M2, B = 67108859, 33554393, 131
    n = len(text)
    h1, h2 = [0] * (n + 1), [0] * (n + 1)
    p1, p2 = [1] * (n + 1), [1] * (n + 1)
    for k, ch in enumerate(text):
        h1[k + 1] = (h1[k] * B + ord(ch)) % M1
        h2[k + 1] = (h2[k] * B + ord(ch)) % M2
        p1[k + 1] = p1[k] * B % M1
        p2[k + 1] = p2[k] * B % M2
    seen = set()
    for half in range(1, n // 2 + 1):
        # run counts how many letters in a row match the letter `half` places later.
        run = 0
        for j in range(n - half):
            ahead = j + half
            if text[j] == text[ahead]:
                run += 1
                if run >= half:
                    start = j - half + 1
                    length = 2 * half
                    end = start + length
                    # The echo's hash: everything up to its end, less the front before it pushed along `length` places.
                    front1 = h1[start] * p1[length] % M1
                    front2 = h2[start] * p2[length] % M2
                    a = (h1[end] - front1) % M1
                    b = (h2[end] - front2) % M2
                    seen.add(a * M2 + b)
            else:
                run = 0
    return len(seen)
