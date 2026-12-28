def smallest_base_segment(segment_size: int, missing_data: str) -> str:
    counts = [0] * 26
    for ch in missing_data:
        counts[ord(ch) - ord('a')] += 1
    if sum(1 for c in counts if c > 0) > segment_size:
        return "-1"

    lo, hi = 1, len(missing_data)
    while lo < hi:
        mid = (lo + hi) // 2
        share = [(c + mid - 1) // mid for c in counts]
        total = sum(share)
        if total <= segment_size:
            hi = mid
        else:
            lo = mid + 1

    need = [(c + lo - 1) // lo for c in counts]
    spare = segment_size - sum(need)
    out = []
    for pos in range(segment_size):
        if spare > 0 or need[0] > 0:
            letter = 'a'
            if need[0] > 0:
                need[0] -= 1
            else:
                spare -= 1
        else:
            i = next(j for j in range(26) if need[j] > 0)
            letter = chr(97 + i)
            need[i] -= 1
        out.append(letter)
    return ''.join(out)
