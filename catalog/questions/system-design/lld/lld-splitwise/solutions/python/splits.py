class Splits:
    """Each rule turns an amount and some people into whole-cent shares, or returns None when the request does not add up."""

    @staticmethod
    def _people_ok(payer, amount, people):
        if not payer or amount <= 0 or not people or not all(people):
            return False
        return len(set(people)) == len(people)

    @staticmethod
    def equal(payer, amount, people):
        if not Splits._people_ok(payer, amount, people):
            return None
        base, extra = divmod(amount, len(people))
        return {p: base + (1 if i < extra else 0) for i, p in enumerate(people)}

    @staticmethod
    def exact(payer, amount, people, shares):
        if not Splits._people_ok(payer, amount, people):
            return None
        if len(shares) != len(people) or any(s < 0 for s in shares):
            return None
        if sum(shares) != amount:
            return None
        return dict(zip(people, shares))

    @staticmethod
    def percent(payer, amount, people, percents):
        if not Splits._people_ok(payer, amount, people):
            return None
        if len(percents) != len(people) or any(p < 0 for p in percents):
            return None
        if sum(percents) != 100:
            return None
        shares = [amount * p // 100 for p in percents]
        left = amount - sum(shares)
        for i, p in enumerate(percents):
            if left == 0:
                break
            if p > 0:
                shares[i] += 1
                left -= 1
        return dict(zip(people, shares))
