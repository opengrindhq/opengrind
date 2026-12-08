from depot.errors import ApiError
from depot.models import Order, Role


class CurrentUser:
    """The signed-in user of the current request."""

    def __init__(self, principal):
        self._principal = principal

    @property
    def principal(self):
        if self._principal is None:
            raise ApiError.unauthorized("authentication required")
        return self._principal

    @property
    def user_id(self) -> int:
        return self.principal.user_id

    @property
    def role(self) -> str:
        return self.principal.role

    @property
    def is_staff(self) -> bool:
        return self.role != Role.CUSTOMER

    @property
    def is_manager(self) -> bool:
        """A manager or an admin."""
        return self.role in (Role.MANAGER, Role.ADMIN)

    def owns(self, order: Order) -> bool:
        return self.role == Role.CUSTOMER and order.customer_id == self.user_id

    def customer_id(self) -> int:
        """403 unless the signed-in user is a customer."""
        if self.role != Role.CUSTOMER:
            raise ApiError.forbidden("only customers can do this")
        return self.user_id


def current_user(request) -> CurrentUser:
    return CurrentUser(getattr(request, "principal", None))
