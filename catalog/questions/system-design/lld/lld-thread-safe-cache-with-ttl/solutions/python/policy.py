class LeastRecentlyUsed:
    """Picks the entry that was used longest ago."""

    def victim(self, entries):
        return min(entries, key=lambda entry: entry.last_used)
