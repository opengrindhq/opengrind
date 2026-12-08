"""One class per state of a session. Each answers the card actions in its own way."""


class Idle:
    """No card in the machine."""

    def name(self):
        return "idle"

    def insert_card(self, session, card):
        if card is None or card.kept:
            return False
        session.move_to(AwaitingPin(), card)
        return True

    def enter_pin(self, session, pin):
        return False

    def eject(self, session):
        return False

    def ready(self):
        return False


class AwaitingPin:
    """A card is in, and the machine waits for its PIN."""

    def name(self):
        return "awaiting-pin"

    def insert_card(self, session, card):
        return False

    def enter_pin(self, session, pin):
        card = session.account
        if card.check_pin(pin):
            session.move_to(Ready(), card)
            return True
        if card.kept:
            session.move_to(Idle(), None)
        return False

    def eject(self, session):
        session.move_to(Idle(), None)
        return True

    def ready(self):
        return False


class Ready:
    """The right PIN is in, so transactions may run."""

    def name(self):
        return "ready"

    def insert_card(self, session, card):
        return False

    def enter_pin(self, session, pin):
        return False

    def eject(self, session):
        session.move_to(Idle(), None)
        return True

    def ready(self):
        return True
