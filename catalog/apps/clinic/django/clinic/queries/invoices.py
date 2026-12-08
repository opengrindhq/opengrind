from django.db.models import Count, Sum

from clinic.models import Invoice


def by_id(invoice_id: int) -> Invoice | None:
    return (Invoice.objects.select_related("appointment__doctor", "patient__user").prefetch_related("lines")
            .filter(pk=invoice_id).first())


def exists_for_appointment(appointment_id: int) -> bool:
    return Invoice.objects.filter(appointment_id=appointment_id).exists()


def id_for_appointment(appointment_id: int) -> int | None:
    return Invoice.objects.filter(appointment_id=appointment_id).values_list("id", flat=True).first()


def for_patient_newest_first(patient_id: int) -> list:
    return list(Invoice.objects.filter(patient_id=patient_id).prefetch_related("lines")
                .order_by("-created_at", "-id"))


def count() -> int:
    return Invoice.objects.count()


def revenue(statuses, start, end) -> dict:
    """Totals of the invoices with one of these statuses that were issued in [start, end)."""
    return (Invoice.objects.filter(status__in=statuses, issued_at__gte=start, issued_at__lt=end)
            .aggregate(invoices=Count("id"), subtotal=Sum("subtotal"), discounts=Sum("discount"),
                       insurance=Sum("insurance_share"), patient_due=Sum("patient_due")))
