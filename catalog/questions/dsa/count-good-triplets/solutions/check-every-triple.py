def count_good_triplets(arr, a, b, c):
    n = len(arr)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            gap_ij = abs(arr[i] - arr[j])
            if gap_ij > a:
                continue  # every triple starting with this pair fails
            for k in range(j + 1, n):
                gap_jk = abs(arr[j] - arr[k])
                gap_ik = abs(arr[i] - arr[k])
                good = gap_jk <= b and gap_ik <= c
                if good:
                    count += 1
    return count
