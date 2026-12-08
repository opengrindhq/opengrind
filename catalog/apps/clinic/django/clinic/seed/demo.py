"""Fixed demo data for March 2027: an admin, four doctors, six patients, a month of visits and three invoices. The
README lists it. The ids are stable because the tables start empty and rows are inserted in this order.

It runs from a migration, so it takes that migration's models (`apps`) rather than importing them.
"""
from datetime import date, datetime, time, timedelta
from decimal import Decimal

from django.contrib.auth.hashers import make_password

CREATED = datetime(2027, 2, 20, 15, 0)
MON, TUE, WED, THU, FRI = 1, 2, 3, 4, 5


def utc(text: str) -> datetime:
    """An instant written `2027-03-01T15:00`, in UTC."""
    return datetime.fromisoformat(text)


def load(apps):
    User = apps.get_model("clinic", "User")
    Doctor = apps.get_model("clinic", "Doctor")
    WorkingHours = apps.get_model("clinic", "WorkingHours")
    Patient = apps.get_model("clinic", "Patient")
    Appointment = apps.get_model("clinic", "Appointment")
    Invoice = apps.get_model("clinic", "Invoice")
    InvoiceLine = apps.get_model("clinic", "InvoiceLine")
    if User.objects.exists():
        return

    admin_hash = make_password("admin-pass-1")
    doctor_hash = make_password("doctor-pass-1")
    patient_hash = make_password("patient-pass-1")

    User.objects.create(email="admin@clinic.test", password_hash=admin_hash, full_name="Front Desk", role="ADMIN",
                        created_at=CREATED)

    def doctor(email, name, specialty, room, slot_minutes, fee, start, end, days):
        user = User.objects.create(email=email, password_hash=doctor_hash, full_name=name, role="DOCTOR",
                                   created_at=CREATED)
        made = Doctor.objects.create(user=user, specialty=specialty, room=room, slot_minutes=slot_minutes,
                                     consultation_fee=Decimal(fee))
        for day in days:
            WorkingHours.objects.create(doctor=made, day_of_week=day, start_time=start, end_time=end)
        return made

    def patient(email, name, born, insurer, cover):
        user = User.objects.create(email=email, password_hash=patient_hash, full_name=name, role="PATIENT",
                                   created_at=CREATED)
        return Patient.objects.create(user=user, date_of_birth=date.fromisoformat(born), insurer=insurer,
                                      insurance_cover_percent=cover if insurer else 0)

    okafor = doctor("maya.okafor@clinic.test", "Dr Maya Okafor", "General practice", "1", 30, "80.00",
                    time(9), time(12), [MON, TUE, WED, THU, FRI])
    lindqvist = doctor("tomas.lindqvist@clinic.test", "Dr Tomas Lindqvist", "Dermatology", "2", 30, "120.00",
                       time(13), time(17), [MON, WED])
    raman = doctor("priya.raman@clinic.test", "Dr Priya Raman", "Paediatrics", "3", 20, "90.00",
                   time(9), time(13), [TUE, THU])
    vale = doctor("henrik.vale@clinic.test", "Dr Henrik Vale", "Physiotherapy", "4", 45, "70.00",
                  time(14), time(17), [MON, TUE, WED, THU])

    ana = patient("ana.silva@clinic.test", "Ana Silva", "1988-04-12", "Bluefield Health", 80)
    ben = patient("ben.carter@clinic.test", "Ben Carter", "1975-11-02", None, 0)
    chloe = patient("chloe.nguyen@clinic.test", "Chloe Nguyen", "1992-07-23", "Harbor Mutual", 50)
    david = patient("david.mensah@clinic.test", "David Mensah", "1969-01-30", None, 0)
    elena = patient("elena.rossi@clinic.test", "Elena Rossi", "2001-09-14", "Bluefield Health", 80)
    farid = patient("farid.haddad@clinic.test", "Farid Haddad", "1983-05-05", "Harbor Mutual", 50)

    def visit(doctor_, patient_, start, reason, status="BOOKED", note=None, cancelled_at=None, late=False):
        starts_at = datetime.fromisoformat(start)
        return Appointment.objects.create(
            doctor=doctor_, patient=patient_, starts_at=starts_at,
            ends_at=starts_at + timedelta(minutes=doctor_.slot_minutes),
            status=status, reason=reason, note=note, late_cancellation=late,
            cancelled_at=utc(cancelled_at) if cancelled_at else None, created_at=CREATED)

    # 1-6: the first week of March.
    a1 = visit(okafor, ana, "2027-03-01T09:00", "Persistent cough", "COMPLETED", "Prescribed rest and fluids")
    visit(okafor, ben, "2027-03-01T09:30", "Blood pressure check", "COMPLETED")
    visit(lindqvist, chloe, "2027-03-01T13:00", "Rash on forearm", "COMPLETED")
    a4 = visit(raman, david, "2027-03-02T09:00", "Child's vaccination", "NO_SHOW", "No answer on the phone")
    visit(okafor, elena, "2027-03-03T10:00", "Sore throat", "CANCELLED", cancelled_at="2027-03-02T23:00", late=True)
    a6 = visit(vale, farid, "2027-03-04T14:00", "Knee rehabilitation", "COMPLETED")
    # 7-15: the second week.
    visit(lindqvist, ana, "2027-03-08T13:30", "Mole check", "COMPLETED")
    visit(okafor, ben, "2027-03-08T10:00", "Follow-up", "NO_SHOW")
    visit(vale, chloe, "2027-03-09T14:45", "Back pain", "NO_SHOW")
    visit(okafor, david, "2027-03-10T09:00", "Headaches", "CANCELLED", cancelled_at="2027-03-09T20:00", late=True)
    visit(raman, elena, "2027-03-11T09:20", "Allergy review", "COMPLETED")
    visit(okafor, farid, "2027-03-11T11:00", "Flu jab", "CANCELLED", cancelled_at="2027-03-05T16:00")
    visit(okafor, ana, "2027-03-12T09:00", "Test results")
    visit(lindqvist, ben, "2027-03-10T14:00", "Skin check")
    visit(okafor, chloe, "2027-03-12T10:30", "Prescription renewal", "CANCELLED", cancelled_at="2027-03-08T14:00")
    # 16-22: today (Monday 15 March) and later.
    visit(vale, david, "2027-03-15T14:00", "Shoulder mobility")
    visit(lindqvist, farid, "2027-03-15T13:00", "Eczema", "CANCELLED", cancelled_at="2027-03-15T00:30", late=True)
    visit(raman, ana, "2027-03-16T09:00", "Child's check-up")
    visit(okafor, chloe, "2027-03-17T09:00", "Annual check")
    visit(lindqvist, elena, "2027-03-22T13:00", "Acne follow-up")
    visit(okafor, ben, "2027-03-24T11:30", "Blood test results")
    visit(vale, farid, "2027-03-29T15:30", "Knee rehabilitation")

    def invoice(number, appointment, created, discount_percent, lines, subtotal, discount, insurance, due,
                status, issued=None, paid=None):
        made = Invoice.objects.create(
            number=number, appointment=appointment, patient_id=appointment.patient_id, status=status,
            discount_percent=discount_percent, subtotal=Decimal(subtotal), discount=Decimal(discount),
            insurance_share=Decimal(insurance), patient_due=Decimal(due), created_at=utc(created),
            issued_at=utc(issued) if issued else None, paid_at=utc(paid) if paid else None)
        for description, quantity, unit_price in lines:
            price = Decimal(unit_price)
            InvoiceLine.objects.create(invoice=made, description=description, quantity=quantity, unit_price=price,
                                       amount=price * quantity)

    invoice("INV-2027-00001", a1, "2027-03-01T15:00", 0, [("Consultation", 1, "80.00")],
            "80.00", "0.00", "64.00", "16.00", "PAID", issued="2027-03-01T15:00", paid="2027-03-03T18:20")
    invoice("INV-2027-00002", a4, "2027-03-02T17:00", 0, [("Missed appointment fee", 1, "40.00")],
            "40.00", "0.00", "0.00", "40.00", "ISSUED", issued="2027-03-02T17:00")
    invoice("INV-2027-00003", a6, "2027-03-04T21:00", 10, [("Consultation", 1, "70.00"), ("Exercise band", 1, "12.50")],
            "82.50", "8.25", "37.13", "37.12", "ISSUED", issued="2027-03-04T21:00")
