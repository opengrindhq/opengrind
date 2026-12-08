class Sizing:
    """Sums on whole numbers that say how a filter of some size will behave."""

    @staticmethod
    def false_alarm_ppm(set_bits, bits, hashes):
        ppm = 1000000
        for _ in range(hashes):
            ppm = ppm * set_bits // bits
        return ppm

    @staticmethod
    def suggest_hashes(bits, items):
        if bits < 1 or items < 1:
            return 0
        k = (bits * 693 + items * 500) // (items * 1000)
        return max(1, min(32, k))
