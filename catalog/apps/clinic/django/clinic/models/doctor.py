from django.db import models

from clinic.models.user import User


class DayOfWeek(models.IntegerChoices):
    MONDAY = 1
    TUESDAY = 2
    WEDNESDAY = 3
    THURSDAY = 4
    FRIDAY = 5
    SATURDAY = 6
    SUNDAY = 7


class Doctor(models.Model):
    user = models.OneToOneField(User, on_delete=models.PROTECT, related_name="doctor")
    specialty = models.CharField(max_length=60)
    room = models.CharField(max_length=20, null=True, blank=True)
    # The length of every appointment with this doctor.
    slot_minutes = models.PositiveIntegerField()
    consultation_fee = models.DecimalField(max_digits=10, decimal_places=2)

    @property
    def full_name(self) -> str:
        return self.user.full_name

    def __str__(self):
        return self.full_name


class WorkingHours(models.Model):
    """One block of a doctor's weekly timetable, such as Monday 09:00-12:00."""

    doctor = models.ForeignKey(Doctor, on_delete=models.CASCADE, related_name="working_hours")
    day_of_week = models.PositiveSmallIntegerField(choices=DayOfWeek.choices)
    start_time = models.TimeField()
    end_time = models.TimeField()

    class Meta:
        ordering = ["day_of_week", "start_time"]
        verbose_name_plural = "working hours"
