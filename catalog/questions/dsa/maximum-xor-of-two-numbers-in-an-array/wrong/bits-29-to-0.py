def find_maximum_xor(nums):
    answer = 0
    for bit in range(29, -1, -1):
        answer <<= 1
        prefixes = {x >> bit for x in nums}
        candidate = answer | 1
        if any((p ^ candidate) in prefixes for p in prefixes):
            answer = candidate
    return answer
