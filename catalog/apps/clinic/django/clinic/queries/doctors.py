from django.db.models import Prefetch

from clinic.models import Doctor, WorkingHours


def _with_hours():
    return Doctor.objects.select_related("user").prefetch_related(
        Prefetch("working_hours", queryset=WorkingHours.objects.order_by("day_of_week", "start_time")))


def by_id(doctor_id: int) -> Doctor | None:
    return _with_hours().filter(pk=doctor_id).first()


def by_user_id(user_id: int) -> Doctor | None:
    return Doctor.objects.select_related("user").filter(user_id=user_id).first()


def search(specialty: str | None) -> list:
    """Every doctor, or those of one specialty (case doesn't matter), by name."""
    doctors = _with_hours()
    if specialty is not None:
        doctors = doctors.filter(specialty__iexact=specialty)
    return list(doctors.order_by("user__full_name"))


def hours_on(doctor_id: int, day_of_week: int) -> list:
    return list(WorkingHours.objects.filter(doctor_id=doctor_id, day_of_week=day_of_week).order_by("start_time"))
