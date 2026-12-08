"""Doctors, their weekly hours, their free slots and their day's list."""
from datetime import date, datetime, timedelta

from django.db import transaction

from clinic.errors import ApiError
from clinic.models import AppointmentStatus, DayOfWeek, Doctor, WorkingHours
from clinic.queries import appointments, doctors
from clinic.security.current_user import CurrentUser
from clinic.services.appointment_mapper import to_response as appointment_response
from clinic.util import formats, money
from clinic.util.clinic_time import clinic_time
from clinic.util.time_range import TimeRange


def list_doctors(specialty: str | None) -> list:
    wanted = specialty.strip() if specialty and specialty.strip() else None
    return [to_response(d) for d in doctors.search(wanted)]


def get(doctor_id: int) -> dict:
    return to_response(find(doctor_id))


@transaction.atomic
def replace_hours(actor: CurrentUser, doctor_id: int, data: dict) -> dict:
    doctor = find(doctor_id)
    require_self_or_admin(actor, doctor)
    blocks = sorted(data["blocks"], key=lambda b: (b["dayOfWeek"], b["start"]))
    for i, block in enumerate(blocks):
        if block["end"] <= block["start"]:
            raise ApiError.bad_request("blocks: each block must end after it starts")
        before = blocks[i - 1] if i > 0 else None
        if before and before["dayOfWeek"] == block["dayOfWeek"] and before["end"] > block["start"]:
            raise ApiError.bad_request(f"blocks: two blocks on {block['dayOfWeek'].name} overlap")
    doctor.working_hours.all().delete()
    WorkingHours.objects.bulk_create(
        WorkingHours(doctor=doctor, day_of_week=b["dayOfWeek"], start_time=b["start"], end_time=b["end"])
        for b in blocks)
    return to_response(find(doctor_id))


def free_slots(doctor_id: int, day: date) -> dict:
    """The doctor's free slots on a day: every slot of their hours that day that hasn't started yet and that no
    appointment (other than a cancelled one) takes up."""
    doctor = find(doctor_id)
    now = clinic_time().now()
    start_of_day = datetime.combine(day, datetime.min.time())
    taken = [TimeRange(a.starts_at, a.ends_at)
             for a in appointments.doctor_between(doctor_id, start_of_day, start_of_day + timedelta(days=1))
             if a.status != AppointmentStatus.CANCELLED]
    free = [slot for slot in slots_of(doctor, day)
            if slot.start >= now and not any(slot.overlaps(t) for t in taken)]
    return {"doctorId": doctor_id, "date": formats.day(day),
            "slots": [{"startsAt": formats.local_datetime(s.start), "endsAt": formats.local_datetime(s.end)}
                      for s in free]}


def slots_of(doctor: Doctor, day: date) -> list:
    """Every slot of the doctor's timetable on a day, taken or not."""
    length = timedelta(minutes=doctor.slot_minutes)
    slots = []
    for block in doctors.hours_on(doctor.id, day.isoweekday()):
        start = datetime.combine(day, block.start_time)
        block_end = datetime.combine(day, block.end_time)
        while start + length <= block_end:
            slots.append(TimeRange.of(start, doctor.slot_minutes))
            start += length
    return slots


def day_list(actor: CurrentUser, doctor_id: int, day: date) -> list:
    """The doctor's appointments on a day, cancelled ones included, in time order."""
    doctor = find(doctor_id)
    require_self_or_admin(actor, doctor)
    start_of_day = datetime.combine(day, datetime.min.time())
    return [appointment_response(a)
            for a in appointments.doctor_between(doctor_id, start_of_day, start_of_day + timedelta(days=1))]


def find(doctor_id: int) -> Doctor:
    doctor = doctors.by_id(doctor_id)
    if doctor is None:
        raise ApiError.not_found("doctor", doctor_id)
    return doctor


def require_self_or_admin(actor: CurrentUser, doctor: Doctor):
    if not actor.is_admin and not actor.is_doctor(doctor):
        raise ApiError.forbidden("only this doctor or an admin can do this")


def to_response(doctor: Doctor) -> dict:
    return {
        "id": doctor.id,
        "fullName": doctor.full_name,
        "specialty": doctor.specialty,
        "room": doctor.room,
        "slotMinutes": doctor.slot_minutes,
        "consultationFee": money.text(doctor.consultation_fee),
        "workingHours": [{"dayOfWeek": DayOfWeek(h.day_of_week).name, "start": formats.clock_time(h.start_time),
                          "end": formats.clock_time(h.end_time)} for h in doctor.working_hours.all()],
    }
