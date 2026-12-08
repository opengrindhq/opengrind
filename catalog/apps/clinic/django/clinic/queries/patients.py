from clinic.models import Patient


def by_id(patient_id: int) -> Patient | None:
    return Patient.objects.select_related("user").filter(pk=patient_id).first()


def by_user_id(user_id: int) -> Patient | None:
    return Patient.objects.select_related("user").filter(user_id=user_id).first()
