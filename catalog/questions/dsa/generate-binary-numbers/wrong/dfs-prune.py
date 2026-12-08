def generate_binary_numbers(n: int) -> list[str]:
    # Wrong on purpose: depth-first growth follows one branch to the bottom before the next.
    result = []

    def visit(s):
        if int(s, 2) > n:
            return
        result.append(s)
        visit(s + '0')
        visit(s + '1')

    visit('1')
    return result
