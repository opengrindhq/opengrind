def is_sum_equal(first_word: str, second_word: str, target_word: str) -> bool:
    numbers = []  # the number each word makes
    for word in [first_word, second_word, target_word]:
        number = 0
        for i, letter in enumerate(word):
            digit = ord(letter) - ord("a")  # a is 0, j is 9
            right = len(word) - 1 - i  # letters to its right
            place = 1
            for _ in range(right):
                place *= 10
            part = digit * place
            number += part
        numbers.append(number)
    total = numbers[0] + numbers[1]
    return total == numbers[2]
