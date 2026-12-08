class WholeNumber:
    """Reads a whole number written in digits, with an optional minus, 1 to 15 digits long."""

    @staticmethod
    def parse(text, allow_minus):
        minus = text.startswith("-")
        if minus and not allow_minus:
            return None
        digits = text[1:] if minus else text
        if digits == "" or len(digits) > 15 or any(c < "0" or c > "9" for c in digits):
            return None
        value = int(digits)
        return -value if minus else value
