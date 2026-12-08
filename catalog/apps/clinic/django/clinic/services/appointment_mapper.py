"""The API's view of an appointment."""
from clinic.models import Appointment
from clinic.queries import invoices
from clinic.util import formats


def to_response(a: Appointment) -> dict:
    return {
        "id": a.id,
        "doctorId": a.doctor_id,
        "doctorName": a.doctor.full_name,
        "patientId": a.patient_id,
        "patientName": a.patient.full_name,
        "startsAt": formats.local_datetime(a.starts_at),
        "endsAt": formats.local_datetime(a.ends_at),
        "status": a.status,
        "reason": a.reason,
        "note": a.note,
        "lateCancellation": a.late_cancellation,
        "invoiceId": invoices.id_for_appointment(a.id),
    }
