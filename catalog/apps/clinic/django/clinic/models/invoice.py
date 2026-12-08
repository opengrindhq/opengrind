from django.db import models

from clinic.models.appointment import Appointment
from clinic.models.patient import Patient


class InvoiceStatus(models.TextChoices):
    """DRAFT -> ISSUED -> PAID; a DRAFT or ISSUED invoice may be VOIDed."""

    DRAFT = "DRAFT"
    ISSUED = "ISSUED"
    PAID = "PAID"
    VOID = "VOID"


class Invoice(models.Model):
    """The bill for one appointment. The four amounts are stored as computed when the invoice was made, so a later
    change to a patient's insurance doesn't rewrite old bills."""

    number = models.CharField(max_length=20, unique=True)
    appointment = models.OneToOneField(Appointment, on_delete=models.PROTECT, related_name="invoice")
    patient = models.ForeignKey(Patient, on_delete=models.PROTECT, related_name="invoices")
    status = models.CharField(max_length=10, choices=InvoiceStatus.choices, default=InvoiceStatus.DRAFT)
    discount_percent = models.PositiveSmallIntegerField(default=0)
    subtotal = models.DecimalField(max_digits=12, decimal_places=2)
    discount = models.DecimalField(max_digits=12, decimal_places=2)
    insurance_share = models.DecimalField(max_digits=12, decimal_places=2)
    patient_due = models.DecimalField(max_digits=12, decimal_places=2)
    created_at = models.DateTimeField()
    issued_at = models.DateTimeField(null=True, blank=True)
    paid_at = models.DateTimeField(null=True, blank=True)

    def issue(self, at):
        self.status = InvoiceStatus.ISSUED
        self.issued_at = at

    def pay(self, at):
        self.status = InvoiceStatus.PAID
        self.paid_at = at

    def void(self):
        self.status = InvoiceStatus.VOID


class InvoiceLine(models.Model):
    invoice = models.ForeignKey(Invoice, on_delete=models.CASCADE, related_name="lines")
    description = models.CharField(max_length=120)
    quantity = models.PositiveIntegerField()
    unit_price = models.DecimalField(max_digits=10, decimal_places=2)
    amount = models.DecimalField(max_digits=12, decimal_places=2)

    class Meta:
        ordering = ["id"]
