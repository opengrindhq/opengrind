def kth_character(k: int, operations: list[int]) -> str:
    word = "a"
    for operation in operations:
        copy = ""
        for letter in word:
            if operation == 1:
                letter = "a" if letter == "z" else chr(ord(letter) + 1)
            copy += letter
        word += copy  # the word is now twice as long
    return word[k - 1]
