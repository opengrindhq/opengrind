def count_ways(ranges: list[list[int]]) -> int:
    MOD = 10**9 + 7
    n = len(ranges)
    cluster_of = [0] * n  # 0 means no cluster yet
    clusters = 0
    ways = 1
    for first in range(n):
        if cluster_of[first] != 0:
            continue
        clusters += 1
        ways = ways * 2 % MOD
        cluster_of[first] = clusters
        members = [first]
        for i in members:  # members grows while we walk it
            start, end = ranges[i]
            found = []
            for j in range(n):
                if cluster_of[j] == 0 and ranges[j][0] <= end and start <= ranges[j][1]:
                    cluster_of[j] = clusters
                    found.append(j)
            members.extend(found)
    return ways
