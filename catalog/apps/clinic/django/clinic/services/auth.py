from django.contrib.auth.hashers import check_password, make_password
from django.db import transaction

from clinic.config.clock import get_clock
from clinic.errors import ApiError
from clinic.models import Patient, Role, User
from clinic.queries import doctors, patients, users
from clinic.security.tokens import token_service
from clinic.util import formats

BAD_LOGIN = "invalid email or password"


@transaction.atomic
def register(data: dict) -> dict:
    email = data["email"].strip().lower()
    if users.email_taken(email):
        raise ApiError.conflict("an account with this email already exists")
    user = User.objects.create(email=email, password_hash=make_password(data["password"]),
                               full_name=data["fullName"].strip(), role=Role.PATIENT, created_at=get_clock().now())
    patient = Patient.objects.create(user=user, date_of_birth=data["dateOfBirth"], phone=data["phone"])
    return profile_response(user, patient.id, None)


def login(data: dict) -> dict:
    user = users.by_email(data["email"].strip())
    if user is None or not check_password(data["password"], user.password_hash):
        raise ApiError.unauthorized(BAD_LOGIN)
    issued = token_service().issue(user.id, user.role)
    return {"token": issued.token, "expiresAt": formats.instant(issued.expires_at), "userId": user.id,
            "role": user.role}


def profile(user_id: int) -> dict:
    user = users.by_id(user_id)
    if user is None:
        raise ApiError.unauthorized("account no longer exists")
    patient = patients.by_user_id(user_id) if user.role == Role.PATIENT else None
    doctor = doctors.by_user_id(user_id) if user.role == Role.DOCTOR else None
    return profile_response(user, patient and patient.id, doctor and doctor.id)


def profile_response(user: User, patient_id, doctor_id) -> dict:
    """Who is signed in. `patientId` and `doctorId` are set for those roles only: they are the ids the rest of the
    API uses."""
    return {"userId": user.id, "email": user.email, "fullName": user.full_name, "role": user.role,
            "patientId": patient_id, "doctorId": doctor_id}
