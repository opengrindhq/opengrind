def split_into_fibonacci(num: str) -> list[int]:
    # Wrong on purpose: never checks that a number is below 2^31.
    n = len(num)
    for first_len in range(1, n + 1):
        if first_len > 1 and num[0] == "0":
            break
        first = int(num[:first_len])
        for second_len in range(1, n - first_len + 1):
            if second_len > 1 and num[first_len] == "0":
                break
            second = int(num[first_len:first_len + second_len])
            seq = [first, second]
            pos = first_len + second_len
            while pos < n:
                nxt = seq[-1] + seq[-2]
                text = str(nxt)
                if not num.startswith(text, pos):
                    break
                seq.append(nxt)
                pos += len(text)
            if pos == n and len(seq) >= 3:
                return seq
    return []
