"""Reminds patients of their visit a day ahead. "Sending" is a log line for now; the record of it
(`reminder_sent_at`) is what keeps a patient from getting two. `manage.py run_reminders` runs it on a timer, and
the desk can run it at once through the API."""
import logging

from django.db import transaction

from clinic.config import clinic_settings
from clinic.config.clock import get_clock
from clinic.models import AppointmentStatus
from clinic.queries import appointments
from clinic.util.clinic_time import clinic_time

log = logging.getLogger(__name__)


@transaction.atomic
def send_due_reminders() -> int:
    """Sends a reminder for every booked visit that starts within the lead time and has none yet."""
    now = clinic_time().now()
    horizon = now + clinic_settings().reminder_lead_time
    sent_at = get_clock().now()
    booked = appointments.with_status(AppointmentStatus.BOOKED)
    sent = 0
    for appointment in booked:
        if appointment.reminder_sent_at is not None:
            continue
        if appointment.starts_at < now or appointment.starts_at > horizon:
            continue
        log.info("reminder: appointment %s with %s at %s", appointment.id, appointment.doctor.full_name,
                 appointment.starts_at)
        appointment.mark_reminder_sent(sent_at)
        appointment.save(update_fields=["reminder_sent_at"])
        sent += 1
    return sent
