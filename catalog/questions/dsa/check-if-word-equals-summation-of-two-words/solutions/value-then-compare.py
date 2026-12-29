def is_sum_equal(first_word: str, second_word: str, target_word: str) -> bool:
    numbers = []  # the number each word makes
    for word in [first_word, second_word, target_word]:
        number = 0
        for letter in word:
            digit = ord(letter) - ord("a")  # a is 0, j is 9
            shifted = number * 10  # move the digits so far one place left
            number = shifted + digit
        numbers.append(number)
    total = numbers[0] + numbers[1]
    return total == numbers[2]
