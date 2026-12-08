"""Closing a visit once it has started: the patient came (completed) or didn't (no-show). Only the appointment's
doctor or the front desk may do it."""
from django.db import transaction

from clinic.errors import ApiError
from clinic.models import Appointment, AppointmentStatus, Role
from clinic.security.current_user import CurrentUser
from clinic.services import appointments as appointment_service
from clinic.services import invoices as invoice_service
from clinic.services.appointment_mapper import to_response
from clinic.services.text import blank_to_none
from clinic.util.clinic_time import clinic_time


@transaction.atomic
def complete(actor: CurrentUser, appointment_id: int, note: str | None) -> dict:
    appointment = _load_for_outcome(actor, appointment_id)
    if appointment.status != AppointmentStatus.BOOKED:
        raise ApiError.conflict("only a booked appointment can be completed")
    appointment.complete(blank_to_none(note))
    appointment.save()
    return to_response(appointment)


@transaction.atomic
def mark_no_show(actor: CurrentUser, appointment_id: int, note: str | None, charge_fee: bool) -> dict:
    """Records that the patient didn't come. With `charge_fee`, also issues an invoice for the clinic's
    missed-appointment fee."""
    appointment = _load_for_outcome(actor, appointment_id)
    if appointment.status != AppointmentStatus.BOOKED:
        raise ApiError.conflict("only a booked appointment can be marked as a no-show")
    appointment.mark_no_show(blank_to_none(note))
    appointment.save()
    if charge_fee:
        invoice_service.charge_no_show_fee(appointment)
    return to_response(appointment)


def _load_for_outcome(actor: CurrentUser, appointment_id: int) -> Appointment:
    appointment = appointment_service.find(appointment_id)
    if actor.role == Role.DOCTOR and not actor.is_doctor(appointment.doctor):
        raise ApiError.forbidden("not your patient's appointment")
    if clinic_time().now() < appointment.starts_at:
        raise ApiError.conflict("the appointment has not started yet")
    return appointment
