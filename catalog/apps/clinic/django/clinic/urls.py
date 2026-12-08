from django.urls import path

from clinic.views import admin, appointments, auth, doctors, invoices, patients, reports

urlpatterns = [
    path("auth/register", auth.register),
    path("auth/login", auth.login),
    path("me", auth.me),
    path("doctors", doctors.doctor_list),
    path("doctors/<int:doctor_id>", doctors.doctor_detail),
    path("doctors/<int:doctor_id>/slots", doctors.free_slots),
    path("doctors/<int:doctor_id>/appointments", doctors.day_list),
    path("doctors/<int:doctor_id>/hours", doctors.working_hours),
    path("appointments", appointments.book),
    path("appointments/mine", appointments.mine),
    path("appointments/<int:appointment_id>", appointments.detail),
    path("appointments/<int:appointment_id>/reschedule", appointments.reschedule),
    path("appointments/<int:appointment_id>/cancel", appointments.cancel),
    path("appointments/<int:appointment_id>/complete", appointments.complete),
    path("appointments/<int:appointment_id>/no-show", appointments.no_show),
    path("patients/<int:patient_id>", patients.detail),
    path("patients/<int:patient_id>/attendance", patients.attendance),
    path("admin/patients/<int:patient_id>/insurance", admin.set_insurance),
    path("admin/reminders/run", admin.run_reminders),
    path("invoices", invoices.create),
    path("invoices/mine", invoices.mine),
    path("invoices/<int:invoice_id>", invoices.detail),
    path("invoices/<int:invoice_id>/issue", invoices.issue),
    path("invoices/<int:invoice_id>/pay", invoices.pay),
    path("invoices/<int:invoice_id>/void", invoices.void),
    path("reports/daily", reports.daily),
    path("reports/missed", reports.missed),
    path("reports/revenue", reports.revenue),
]
