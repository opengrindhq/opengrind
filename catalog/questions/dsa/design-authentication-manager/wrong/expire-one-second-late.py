from collections import deque


class AuthenticationManager:
    # Wrong on purpose: a token is dropped only after its expiry time has passed, not at it.
    def __init__(self, time_to_live: int):
        self.time_to_live = time_to_live
        self.expiry = {}
        self.order = deque()

    def _remember(self, token_id: str, current_time: int) -> None:
        expires = current_time + self.time_to_live
        self.expiry[token_id] = expires
        self.order.append((token_id, expires))

    def _purge(self, current_time: int) -> None:
        while self.order and self.order[0][1] < current_time:
            token, expires = self.order.popleft()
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
