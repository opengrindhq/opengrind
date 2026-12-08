from collections import deque


class AuthenticationManager:
    def __init__(self, time_to_live: int):
        self.time_to_live = time_to_live
        self.expiry = {}  # token id -> expiry time, for tokens still in the store
        self.order = deque()  # (token id, expiry) pairs in the order their expiries were set

    def _remember(self, token_id: str, current_time: int) -> None:
        expires = current_time + self.time_to_live
        self.expiry[token_id] = expires
        self.order.append((token_id, expires))

    def _purge(self, current_time: int) -> None:
        while self.order and self.order[0][1] <= current_time:
            token, expires = self.order.popleft()
            # A pair left over from an earlier renewal no longer matches the dictionary, so it is skipped.
            if self.expiry.get(token) == expires:
                del self.expiry[token]

    def generate(self, token_id: str, current_time: int) -> None:
        self._remember(token_id, current_time)

    def renew(self, token_id: str, current_time: int) -> None:
        self._purge(current_time)
        if token_id in self.expiry:
            self._remember(token_id, current_time)

    def count_unexpired_tokens(self, current_time: int) -> int:
        self._purge(current_time)
        return len(self.expiry)
