def smallest_base_segment(segment_size: int, missing_data: str) -> str:
    counts = [0] * 26
    for ch in missing_data:
        counts[ord(ch) - ord('a')] += 1
    if sum(1 for c in counts if c > 0) > segment_size:
        return "-1"

    def needed(copies: int) -> int:
        return sum((c + copies - 1) // copies for c in counts)

    lo, hi = 1, len(missing_data)
    while lo < hi:
        mid = (lo + hi) // 2
        if needed(mid) <= segment_size:
            hi = mid
        else:
            lo = mid + 1

    need = [(c + lo - 1) // lo for c in counts]
    spare = segment_size - sum(need)
    out = []
    for _ in range(segment_size):
        if spare > 0 or need[0] > 0:
            if need[0] > 0:
                need[0] -= 1
            else:
                spare -= 1
            out.append('a')
        else:
            i = next(j for j in range(26) if need[j] > 0)
            need[i] -= 1
            out.append(chr(97 + i))
    return ''.join(out)
