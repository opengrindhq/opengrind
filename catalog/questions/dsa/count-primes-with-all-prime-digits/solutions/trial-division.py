def count_megaprimes(queries):
    def is_prime(n):
        if n < 2:
            return False
        for d in range(2, n):
            if n % d == 0:
                return False
        return True

    def all_prime_digits(n):
        return all(c in '2357' for c in str(n))

    answer = []
    for left, right in queries:
        count = 0
        for n in range(left, right + 1):
            if is_prime(n) and all_prime_digits(n):
                count += 1
        answer.append(count)
    return answer
