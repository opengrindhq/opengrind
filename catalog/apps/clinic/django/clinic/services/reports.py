"""The front desk's reports. Date ranges are clinic days, both ends included."""
from datetime import date, datetime, timedelta

from clinic.errors import ApiError
from clinic.models import AppointmentStatus, InvoiceStatus
from clinic.queries import appointments, invoices
from clinic.util import formats, money
from clinic.util.clinic_time import clinic_time

MAX_RANGE_DAYS = 92


def daily(day: date) -> dict:
    start = datetime.combine(day, datetime.min.time())
    counts = appointments.status_counts(start, start + timedelta(days=1))
    return {
        "date": formats.day(day),
        "booked": counts.get(AppointmentStatus.BOOKED, 0),
        "completed": counts.get(AppointmentStatus.COMPLETED, 0),
        "noShows": counts.get(AppointmentStatus.NO_SHOW, 0),
        "cancelled": counts.get(AppointmentStatus.CANCELLED, 0),
    }


def missed(first: date, last: date) -> dict:
    """No-shows and late cancellations per doctor, for visits that were due in the range. Doctors with none are
    left out; the most missed come first, then by name."""
    _check_range(first, last)
    start = datetime.combine(first, datetime.min.time())
    per_doctor = {}
    for a in appointments.missed(start, datetime.combine(last + timedelta(days=1), datetime.min.time())):
        row = per_doctor.setdefault(a.doctor_id, {"doctorId": a.doctor_id, "doctorName": a.doctor.full_name,
                                                   "noShows": 0, "lateCancellations": 0, "missed": 0})
        row["noShows" if a.status == AppointmentStatus.NO_SHOW else "lateCancellations"] += 1
        row["missed"] += 1
    rows = sorted(per_doctor.values(), key=lambda r: (-r["missed"], r["doctorName"]))
    return {"from": formats.day(first), "to": formats.day(last), "doctors": rows}


def revenue(first: date, last: date) -> dict:
    """What was billed on invoices issued in the range and not voided."""
    _check_range(first, last)
    time = clinic_time()
    row = invoices.revenue([InvoiceStatus.ISSUED, InvoiceStatus.PAID], time.start_of_day(first),
                           time.start_of_day(last + timedelta(days=1)))
    return {
        "from": formats.day(first),
        "to": formats.day(last),
        "invoices": row["invoices"],
        "subtotal": money.text(row["subtotal"]),
        "discounts": money.text(row["discounts"]),
        "insurance": money.text(row["insurance"]),
        "patientDue": money.text(row["patient_due"]),
    }


def _check_range(first: date, last: date):
    if last < first:
        raise ApiError.bad_request("to: must not be before from")
    if (last - first).days >= MAX_RANGE_DAYS:
        raise ApiError.bad_request(f"to: a report covers at most {MAX_RANGE_DAYS} days")
