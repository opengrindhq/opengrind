"""Sign-up, sign-in and accounts."""
from django.contrib.auth.hashers import check_password, make_password
from django.db import transaction

from depot.config import get_clock
from depot.errors import ApiError
from depot.formats import instant
from depot.models import Role, User
from depot.queries import users
from depot.security.current_user import CurrentUser
from depot.security.tokens import token_service

BAD_LOGIN = "invalid email or password"


@transaction.atomic
def register(data: dict) -> dict:
    """A customer signing up. Staff accounts are made by an admin."""
    return profile_response(_create(data["email"], data["password"], data["fullName"], Role.CUSTOMER))


@transaction.atomic
def create_staff(data: dict) -> dict:
    if data["role"] == Role.CUSTOMER:
        raise ApiError.bad_request("role: customers sign up for themselves")
    return profile_response(_create(data["email"], data["password"], data["fullName"], data["role"]))


def login(data: dict) -> dict:
    user = users.by_email(_normalise(data["email"]))
    if user is None or not check_password(data["password"], user.password_hash):
        raise ApiError.unauthorized(BAD_LOGIN)
    issued = token_service().issue(user.id, user.role)
    return {"token": issued.token, "expiresAt": instant(issued.expires_at), "userId": user.id, "role": user.role}


def me(actor: CurrentUser) -> dict:
    user = users.by_id(actor.user_id)
    if user is None:
        raise ApiError.unauthorized("authentication required")
    return profile_response(user)


def _create(email: str, password: str, full_name: str, role: str) -> User:
    normalised = _normalise(email)
    if users.email_taken(normalised):
        raise ApiError.conflict("an account with this email already exists")
    return User.objects.create(email=normalised, password_hash=make_password(password), full_name=full_name.strip(),
                               role=role, created_at=get_clock().now())


def _normalise(email: str) -> str:
    return email.strip().lower()


def profile_response(user: User) -> dict:
    return {"userId": user.id, "email": user.email, "fullName": user.full_name, "role": user.role}
