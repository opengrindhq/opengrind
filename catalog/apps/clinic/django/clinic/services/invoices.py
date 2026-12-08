from django.db import transaction

from clinic.config import clinic_settings
from clinic.config.clock import get_clock
from clinic.errors import ApiError
from clinic.models import Appointment, AppointmentStatus, Invoice, InvoiceLine, InvoiceStatus
from clinic.queries import appointments, invoices
from clinic.security.current_user import CurrentUser
from clinic.services import invoice_calculator
from clinic.services.invoice_calculator import Line
from clinic.util import formats, money
from clinic.util.clinic_time import clinic_time

NO_SHOW_FEE_LINE = "Missed appointment fee"


@transaction.atomic
def create(actor: CurrentUser, data: dict) -> dict:
    """A draft invoice for a completed visit, by its doctor or the desk. One per appointment."""
    appointment = appointments.by_id(data["appointmentId"])
    if appointment is None:
        raise ApiError.not_found("appointment", data["appointmentId"])
    if not actor.is_admin and not actor.is_doctor(appointment.doctor):
        raise ApiError.forbidden("only the appointment's doctor or an admin can bill it")
    if appointment.status != AppointmentStatus.COMPLETED:
        raise ApiError.conflict("only a completed appointment can be invoiced")
    if invoices.exists_for_appointment(appointment.id):
        raise ApiError.conflict("this appointment already has an invoice")
    lines = [Line(item["description"].strip(), int(item["quantity"]), money.of(item["unitPrice"]))
             for item in data["lines"]]
    cover = appointment.patient.insurance_cover_percent
    invoice = _build(appointment, lines, data["discountPercent"], cover)
    return to_response(invoice)


@transaction.atomic
def charge_no_show_fee(appointment: Appointment) -> Invoice:
    """Bills the missed-appointment fee for a no-show and issues it at once. Insurers don't pay for missed visits,
    so the patient owes all of it."""
    if invoices.exists_for_appointment(appointment.id):
        raise ApiError.conflict("this appointment already has an invoice")
    fee = Line(NO_SHOW_FEE_LINE, 1, money.of(clinic_settings().no_show_fee))
    invoice = _build(appointment, [fee], 0, 0)
    invoice.issue(get_clock().now())
    invoice.save()
    return invoice


def get(actor: CurrentUser, invoice_id: int) -> dict:
    invoice = _find(invoice_id)
    if not (actor.is_admin or actor.is_patient(invoice.patient) or actor.is_doctor(invoice.appointment.doctor)):
        raise ApiError.forbidden("not your invoice")
    return to_response(invoice)


def mine(actor: CurrentUser) -> list:
    patient = actor.patient()
    return [to_response(i) for i in invoices.for_patient_newest_first(patient.id)]


@transaction.atomic
def issue(invoice_id: int) -> dict:
    invoice = _find(invoice_id)
    if invoice.status != InvoiceStatus.DRAFT:
        raise ApiError.conflict("only a draft invoice can be issued")
    invoice.issue(get_clock().now())
    invoice.save()
    return to_response(invoice)


@transaction.atomic
def pay(actor: CurrentUser, invoice_id: int) -> dict:
    invoice = _find(invoice_id)
    if not actor.is_admin and not actor.is_patient(invoice.patient):
        raise ApiError.forbidden("not your invoice")
    if invoice.status != InvoiceStatus.ISSUED:
        raise ApiError.conflict("only an issued invoice can be paid")
    invoice.pay(get_clock().now())
    invoice.save()
    return to_response(invoice)


@transaction.atomic
def void(invoice_id: int) -> dict:
    invoice = _find(invoice_id)
    if invoice.status in (InvoiceStatus.PAID, InvoiceStatus.VOID):
        raise ApiError.conflict("a paid or void invoice can't be voided")
    invoice.void()
    invoice.save()
    return to_response(invoice)


def _build(appointment: Appointment, lines: list, discount_percent: int, cover_percent: int) -> Invoice:
    totals = invoice_calculator.calculate(lines, discount_percent, cover_percent)
    invoice = Invoice.objects.create(
        number=_next_number(), appointment=appointment, patient_id=appointment.patient_id,
        discount_percent=discount_percent, subtotal=totals.subtotal, discount=totals.discount,
        insurance_share=totals.insurance_share, patient_due=totals.patient_due, created_at=get_clock().now())
    InvoiceLine.objects.bulk_create(
        InvoiceLine(invoice=invoice, description=line.description, quantity=line.quantity,
                    unit_price=line.unit_price, amount=amount)
        for line, amount in zip(lines, totals.line_amounts))
    return invoice


def _next_number() -> str:
    """INV-<year>-<five digits>, counting every invoice the clinic has made."""
    following = invoices.count() + 1
    return f"INV-{clinic_time().today().year}-{following:05d}"


def _find(invoice_id: int) -> Invoice:
    invoice = invoices.by_id(invoice_id)
    if invoice is None:
        raise ApiError.not_found("invoice", invoice_id)
    return invoice


def to_response(invoice: Invoice) -> dict:
    return {
        "id": invoice.id,
        "number": invoice.number,
        "appointmentId": invoice.appointment_id,
        "patientId": invoice.patient_id,
        "status": invoice.status,
        "lines": [{"description": line.description, "quantity": line.quantity,
                   "unitPrice": money.text(line.unit_price), "amount": money.text(line.amount)}
                  for line in invoice.lines.all()],
        "discountPercent": invoice.discount_percent,
        "subtotal": money.text(invoice.subtotal),
        "discount": money.text(invoice.discount),
        "insuranceShare": money.text(invoice.insurance_share),
        "patientDue": money.text(invoice.patient_due),
        "issuedAt": formats.instant(invoice.issued_at),
        "paidAt": formats.instant(invoice.paid_at),
    }
