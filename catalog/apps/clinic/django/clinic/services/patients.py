from django.db import transaction

from clinic.errors import ApiError
from clinic.models import AppointmentStatus, Patient, Role
from clinic.queries import appointments, patients
from clinic.security.current_user import CurrentUser
from clinic.util import formats
from clinic.util.clinic_time import clinic_time


def get(actor: CurrentUser, patient_id: int) -> dict:
    patient = _find(patient_id)
    _require_staff_or_self(actor, patient)
    return _to_response(patient)


def attendance(actor: CurrentUser, patient_id: int) -> dict:
    """How a patient has kept their appointments: for the doctors, the desk and the patient."""
    patient = _find(patient_id)
    _require_staff_or_self(actor, patient)
    return {
        "patientId": patient.id,
        "completed": appointments.count_for_patient(patient.id, AppointmentStatus.COMPLETED),
        "noShows": appointments.count_for_patient(patient.id, AppointmentStatus.NO_SHOW),
        "lateCancellations": appointments.count_late_cancellations(patient.id),
        "upcoming": appointments.count_booked_from(patient.id, clinic_time().now()),
    }


@transaction.atomic
def set_insurance(patient_id: int, data: dict) -> dict:
    patient = _find(patient_id)
    insurer = data["insurer"].strip() if data["insurer"] and data["insurer"].strip() else None
    patient.set_insurance(insurer, data["coverPercent"])
    patient.save()
    return _to_response(patient)


def _find(patient_id: int) -> Patient:
    patient = patients.by_id(patient_id)
    if patient is None:
        raise ApiError.not_found("patient", patient_id)
    return patient


def _require_staff_or_self(actor: CurrentUser, patient: Patient):
    if actor.is_admin or actor.role == Role.DOCTOR or actor.is_patient(patient):
        return
    raise ApiError.forbidden("not your record")


def _to_response(p: Patient) -> dict:
    return {"id": p.id, "fullName": p.full_name, "email": p.user.email, "dateOfBirth": formats.day(p.date_of_birth),
            "phone": p.phone, "insurer": p.insurer, "insuranceCoverPercent": p.insurance_cover_percent}
