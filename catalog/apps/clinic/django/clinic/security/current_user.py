from clinic.errors import ApiError
from clinic.models import Doctor, Patient, Role
from clinic.queries import doctors, patients


class CurrentUser:
    """The signed-in user of the current request, and the patient or doctor record behind them."""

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
    def is_admin(self) -> bool:
        return self.role == Role.ADMIN

    def patient(self) -> Patient:
        """The signed-in patient's record; 403 for anyone who isn't a patient."""
        if self.role != Role.PATIENT:
            raise ApiError.forbidden("only patients can do this")
        patient = patients.by_user_id(self.user_id)
        if patient is None:
            raise ApiError.forbidden("no patient record for this account")
        return patient

    def doctor(self) -> Doctor:
        """The signed-in doctor's record; 403 for anyone who isn't a doctor."""
        if self.role != Role.DOCTOR:
            raise ApiError.forbidden("only doctors can do this")
        doctor = doctors.by_user_id(self.user_id)
        if doctor is None:
            raise ApiError.forbidden("no doctor record for this account")
        return doctor

    def is_patient(self, patient: Patient) -> bool:
        return self.role == Role.PATIENT and patient.user_id == self.user_id

    def is_doctor(self, doctor: Doctor) -> bool:
        return self.role == Role.DOCTOR and doctor.user_id == self.user_id


def current_user(request) -> CurrentUser:
    return CurrentUser(getattr(request, "principal", None))
