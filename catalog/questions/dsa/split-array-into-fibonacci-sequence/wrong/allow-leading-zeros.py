LIMIT = 2**31


def split_into_fibonacci(num: str) -> list[int]:
    # Wrong on purpose: reads a piece with a leading zero, such as 00 or 01, as an ordinary number.
    n = len(num)
    for first_len in range(1, n + 1):
        first = int(num[:first_len])
        if first >= LIMIT:
            break
        for second_len in range(1, n - first_len + 1):
            second = int(num[first_len:first_len + second_len])
            if second >= LIMIT:
                break
            seq = [first, second]
            pos = first_len + second_len
            while pos < n:
                nxt = seq[-1] + seq[-2]
                if nxt >= LIMIT:
                    break
                text = str(nxt)
                if not num.startswith(text, pos):
                    break
                seq.append(nxt)
                pos += len(text)
            if pos == n and len(seq) >= 3:
                return seq
    return []
