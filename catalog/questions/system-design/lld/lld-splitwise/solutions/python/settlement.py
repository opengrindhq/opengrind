class Settlement:
    @staticmethod
    def payments(balances):
        """The biggest debtor pays the biggest creditor, ties by name, until every balance is 0."""
        left = {p: b for p, b in balances.items() if b != 0}
        lines = []
        while left:
            creditor = min((p for p in left if left[p] > 0), key=lambda p: (-left[p], p))
            debtor = min((p for p in left if left[p] < 0), key=lambda p: (left[p], p))
            pay = min(left[creditor], -left[debtor])
            lines.append(f"{debtor} pays {creditor} {pay}")
            left[creditor] -= pay
            left[debtor] += pay
            left = {p: b for p, b in left.items() if b != 0}
        return lines
