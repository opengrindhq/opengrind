from django.db.models import Count, Q

from clinic.models import Appointment, AppointmentStatus


def by_id(appointment_id: int) -> Appointment | None:
    return Appointment.objects.select_related("doctor__user", "patient__user").filter(pk=appointment_id).first()


def doctor_overlaps(doctor_id: int, start, end) -> list:
    """The doctor's visits that aren't cancelled and share some time with [start, end)."""
    return list(Appointment.objects
                .filter(doctor_id=doctor_id, starts_at__lt=end, ends_at__gt=start)
                .exclude(status=AppointmentStatus.CANCELLED))


def patient_overlaps(patient_id: int, start, end) -> list:
    """The patient's visits, with any doctor, that aren't cancelled and share some time with [start, end)."""
    return list(Appointment.objects
                .filter(patient_id=patient_id, starts_at__lt=end, ends_at__gt=start)
                .exclude(status=AppointmentStatus.CANCELLED))


def page_for_patient(patient_id: int, offset: int, limit: int) -> tuple[list, int]:
    """One page of the patient's visits, earliest first, and how many there are in all."""
    visits = Appointment.objects.filter(patient_id=patient_id)
    page = visits.select_related("doctor__user", "patient__user").order_by("starts_at", "id")[offset:offset + limit]
    return list(page), visits.count()


def doctor_between(doctor_id: int, start, end) -> list:
    """The doctor's visits starting in [start, end), cancelled ones included, in time order."""
    return list(Appointment.objects
                .filter(doctor_id=doctor_id, starts_at__gte=start, starts_at__lt=end)
                .select_related("doctor__user", "patient__user")
                .order_by("starts_at"))


def with_status(status: str) -> list:
    return list(Appointment.objects.filter(status=status).select_related("doctor__user"))


def count_for_patient(patient_id: int, status: str) -> int:
    return Appointment.objects.filter(patient_id=patient_id, status=status).count()


def count_late_cancellations(patient_id: int) -> int:
    return Appointment.objects.filter(patient_id=patient_id, status=AppointmentStatus.CANCELLED,
                                      late_cancellation=True).count()


def count_booked_from(patient_id: int, start) -> int:
    return Appointment.objects.filter(patient_id=patient_id, status=AppointmentStatus.BOOKED,
                                      starts_at__gte=start).count()


def missed(start, end) -> list:
    """No-shows and late cancellations that started in [start, end), with their doctors."""
    due = Q(starts_at__gte=start) & Q(starts_at__lt=end)
    return list(Appointment.objects
                .filter(due & (Q(status=AppointmentStatus.NO_SHOW) | Q(late_cancellation=True)))
                .select_related("doctor__user")
                .order_by("starts_at"))


def status_counts(start, end) -> dict:
    """How many visits starting in [start, end) have each status."""
    rows = (Appointment.objects.filter(starts_at__gte=start, starts_at__lt=end)
            .values("status").annotate(total=Count("id")).order_by())
    return {row["status"]: row["total"] for row in rows}
