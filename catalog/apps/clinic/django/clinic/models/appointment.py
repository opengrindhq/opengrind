from django.db import models

from clinic.models.doctor import Doctor
from clinic.models.patient import Patient


class AppointmentStatus(models.TextChoices):
    """BOOKED is the only open state. A doctor or the front desk closes a visit as COMPLETED or NO_SHOW once it has
    started; a patient or the front desk may cancel it before then."""

    BOOKED = "BOOKED"
    COMPLETED = "COMPLETED"
    NO_SHOW = "NO_SHOW"
    CANCELLED = "CANCELLED"


class Appointment(models.Model):
    """A visit. `starts_at` and `ends_at` are the clinic's local wall-clock times; the other times are UTC."""

    doctor = models.ForeignKey(Doctor, on_delete=models.PROTECT, related_name="appointments")
    patient = models.ForeignKey(Patient, on_delete=models.PROTECT, related_name="appointments")
    starts_at = models.DateTimeField()
    ends_at = models.DateTimeField()
    status = models.CharField(max_length=16, choices=AppointmentStatus.choices, default=AppointmentStatus.BOOKED)
    reason = models.CharField(max_length=200, null=True, blank=True)
    # What the doctor or the desk wrote when closing the visit.
    note = models.CharField(max_length=500, null=True, blank=True)
    # Cancelled closer to the start than the clinic allows.
    late_cancellation = models.BooleanField(default=False)
    cancelled_at = models.DateTimeField(null=True, blank=True)
    reminder_sent_at = models.DateTimeField(null=True, blank=True)
    created_at = models.DateTimeField()

    class Meta:
        indexes = [
            models.Index(fields=["doctor", "starts_at"], name="idx_appointment_doctor_start"),
            models.Index(fields=["patient", "starts_at"], name="idx_appointment_patient_start"),
        ]

    @property
    def is_booked(self) -> bool:
        return self.status == AppointmentStatus.BOOKED

    def move_to(self, starts_at, ends_at):
        self.starts_at = starts_at
        self.ends_at = ends_at
        self.reminder_sent_at = None

    def cancel(self, at, late: bool):
        self.status = AppointmentStatus.CANCELLED
        self.cancelled_at = at
        self.late_cancellation = late

    def complete(self, note: str | None):
        self.status = AppointmentStatus.COMPLETED
        self.note = note

    def mark_no_show(self, note: str | None):
        self.status = AppointmentStatus.NO_SHOW
        self.note = note

    def mark_reminder_sent(self, at):
        self.reminder_sent_at = at
