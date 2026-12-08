class Recipe:
    """One drink and what it takes, in whole units of each ingredient."""

    def __init__(self, name, amounts):
        self.name = name
        self.amounts = amounts

    @staticmethod
    def of(name, ingredients, quantities):
        """The recipe, or None if the request is not a valid one."""
        if not name or not ingredients or len(ingredients) != len(quantities):
            return None
        amounts = {}
        for ingredient, quantity in zip(ingredients, quantities):
            if not ingredient or quantity <= 0 or ingredient in amounts:
                return None
            amounts[ingredient] = quantity
        return Recipe(name, amounts)
