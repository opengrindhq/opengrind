"""Booking, moving and cancelling appointments, and the patient's own list."""
from datetime import datetime, timedelta

from django.db import transaction

from clinic.config import clinic_settings
from clinic.config.clock import get_clock
from clinic.errors import ApiError
from clinic.models import Appointment, Doctor, Patient
from clinic.queries import appointments, patients
from clinic.security.current_user import CurrentUser
from clinic.services import doctors as doctor_service
from clinic.services.appointment_mapper import to_response
from clinic.services.text import blank_to_none
from clinic.util.clinic_time import clinic_time
from clinic.util.time_range import TimeRange


@transaction.atomic
def book(actor: CurrentUser, data: dict) -> dict:
    patient = _booking_for(actor, data["patientId"])
    doctor = doctor_service.find(data["doctorId"])
    slot = _check_slot(doctor, data["startsAt"])
    if appointments.doctor_overlaps(doctor.id, slot.start, slot.end):
        raise ApiError.conflict("that time is already taken")
    if appointments.patient_overlaps(patient.id, slot.start, slot.end):
        raise ApiError.conflict("the patient already has an appointment at that time")
    appointment = Appointment.objects.create(doctor=doctor, patient=patient, starts_at=slot.start, ends_at=slot.end,
                                             reason=blank_to_none(data["reason"]), created_at=get_clock().now())
    return to_response(appointment)


def get(actor: CurrentUser, appointment_id: int) -> dict:
    appointment = find(appointment_id)
    if not actor.is_admin and not actor.is_patient(appointment.patient) and not actor.is_doctor(appointment.doctor):
        raise ApiError.forbidden("not your appointment")
    return to_response(appointment)


def mine(actor: CurrentUser, page_index: int, size: int) -> dict:
    """The signed-in patient's appointments, earliest first, one page at a time; `page_index` is 0 for the first
    page."""
    patient = actor.patient()
    items, total = appointments.page_for_patient(patient.id, page_index * size, size)
    return {"page": page_index + 1, "size": size, "total": total, "items": [to_response(a) for a in items]}


@transaction.atomic
def reschedule(actor: CurrentUser, appointment_id: int, new_start: datetime) -> dict:
    appointment = find(appointment_id)
    _require_patient_or_admin(actor, appointment)
    _require_booked_and_not_started(appointment, "moved")
    slot = _check_slot(appointment.doctor, new_start)
    others = appointments.doctor_overlaps(appointment.doctor_id, slot.start, slot.end)
    if any(other.id != appointment.id for other in others):
        raise ApiError.conflict("that time is already taken")
    others = appointments.patient_overlaps(appointment.patient_id, slot.start, slot.end)
    if any(other.id != appointment.id for other in others):
        raise ApiError.conflict("the patient already has an appointment at that time")
    appointment.move_to(slot.start, slot.end)
    appointment.save()
    return to_response(appointment)


@transaction.atomic
def cancel(actor: CurrentUser, appointment_id: int) -> dict:
    """Cancels a booked appointment. Cancelling less than the clinic's notice period before the start is allowed but
    recorded as a late cancellation."""
    appointment = find(appointment_id)
    _require_patient_or_admin(actor, appointment)
    _require_booked_and_not_started(appointment, "cancelled")
    notice = timedelta(hours=clinic_settings().late_cancel_hours)
    late = _now() + notice > appointment.starts_at
    appointment.cancel(get_clock().now(), late)
    appointment.save()
    return to_response(appointment)


def find(appointment_id: int) -> Appointment:
    appointment = appointments.by_id(appointment_id)
    if appointment is None:
        raise ApiError.not_found("appointment", appointment_id)
    return appointment


def _check_slot(doctor: Doctor, start: datetime) -> TimeRange:
    """Checks that `start` is a slot the doctor offers and that it can still be booked, and returns the slot."""
    if start.second or start.microsecond:
        raise ApiError.bad_request("startsAt: must be on a whole minute")
    now = _now()
    if start < now:
        raise ApiError.bad_request("startsAt: cannot book a time in the past")
    window = clinic_settings().booking_window_days
    if start > now + timedelta(days=window):
        raise ApiError.bad_request(f"startsAt: bookings open {window} days ahead")
    for slot in doctor_service.slots_of(doctor, start.date()):
        if slot.start == start:
            return slot
    raise ApiError.bad_request("startsAt: not one of the doctor's slots")


def _now() -> datetime:
    return clinic_time().now()


def _booking_for(actor: CurrentUser, patient_id: int | None) -> Patient:
    if actor.is_admin:
        if patient_id is None:
            raise ApiError.bad_request("patientId: is required when the desk books")
        patient = patients.by_id(patient_id)
        if patient is None:
            raise ApiError.not_found("patient", patient_id)
        return patient
    me = actor.patient()
    if patient_id is not None and patient_id != me.id:
        raise ApiError.forbidden("patients can only book for themselves")
    return me


def _require_patient_or_admin(actor: CurrentUser, appointment: Appointment):
    if not actor.is_admin and not actor.is_patient(appointment.patient):
        raise ApiError.forbidden("not your appointment")


def _require_booked_and_not_started(appointment: Appointment, verb: str):
    if not appointment.is_booked:
        raise ApiError.conflict(f"only a booked appointment can be {verb}")
    if appointment.starts_at <= _now():
        raise ApiError.conflict("the appointment has already started")
