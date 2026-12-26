def generate_binary_numbers(n: int) -> list[str]:
    # Wrong on purpose: finishes one branch of the tree before it starts the next, so 100 comes before 11.
    result = []

    def visit(s):
        if int(s, 2) > n:
            return
        result.append(s)
        visit(s + '0')
        visit(s + '1')

    visit('1')
    return result
