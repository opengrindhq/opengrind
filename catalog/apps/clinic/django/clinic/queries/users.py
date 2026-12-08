from clinic.models import User


def by_id(user_id: int) -> User | None:
    return User.objects.filter(pk=user_id).first()


def by_email(email: str) -> User | None:
    return User.objects.filter(email=email).first()


def email_taken(email: str) -> bool:
    return User.objects.filter(email=email).exists()
