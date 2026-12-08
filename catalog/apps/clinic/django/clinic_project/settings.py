"""Settings for the clinic service.

The clinic's own settings are in CLINIC at the end. Most of them can be set from the environment, so a deployment
needs no edit here.
"""
import os
import sys
from datetime import timedelta
from pathlib import Path

BASE_DIR = Path(__file__).resolve().parent.parent

SECRET_KEY = os.environ.get("DJANGO_SECRET_KEY", "dev-only-4b1c9e2f7a0d3c6b8e5f")
DEBUG = os.environ.get("DJANGO_DEBUG", "") == "1"
ALLOWED_HOSTS = os.environ.get("DJANGO_ALLOWED_HOSTS", "localhost,127.0.0.1,[::1]").split(",")

INSTALLED_APPS = [
    "clinic",
]

# No sessions, no CSRF and no admin site: callers sign in with a bearer token on every request (see clinic.security).
MIDDLEWARE = [
    "django.middleware.security.SecurityMiddleware",
    "clinic.errors.ApiErrorMiddleware",
    "clinic.security.middleware.TokenAuthenticationMiddleware",
    "clinic.security.middleware.AccessRulesMiddleware",
]

ROOT_URLCONF = "clinic_project.urls"
WSGI_APPLICATION = "clinic_project.wsgi.application"
APPEND_SLASH = False

DATABASES = {
    "default": {
        "ENGINE": "django.db.backends.sqlite3",
        "NAME": os.environ.get("CLINIC_DB", str(BASE_DIR / "clinic.sqlite3")),
    }
}
DEFAULT_AUTO_FIELD = "django.db.models.BigAutoField"

# Appointment times are the clinic's wall-clock times and event timestamps are UTC (see clinic.util.clinic_time),
# so the database holds plain datetimes and the code says which kind each one is.
USE_TZ = False
TIME_ZONE = "UTC"
USE_I18N = False
LANGUAGE_CODE = "en-us"

# `manage.py test` hashes passwords with a fast hasher, so that signing up takes milliseconds.
if sys.argv[1:2] == ["test"]:
    PASSWORD_HASHERS = ["django.contrib.auth.hashers.MD5PasswordHasher"]

LOGGING = {
    "version": 1,
    "disable_existing_loggers": False,
    "handlers": {"console": {"class": "logging.StreamHandler"}},
    "root": {"handlers": ["console"], "level": os.environ.get("CLINIC_LOG_LEVEL", "INFO")},
    # A 4xx is an answer, not a problem worth a log line.
    "loggers": {"django.request": {"level": "ERROR"}},
}

CLINIC = {
    # The clinic's own time zone: every date and time in the API is local to it.
    "ZONE": os.environ.get("CLINIC_ZONE", "America/New_York"),
    # Empty means the real clock. Set it to an instant such as 2027-03-15T13:00:00Z to freeze time.
    "CLOCK_FIXED_INSTANT": os.environ.get("CLINIC_CLOCK_FIXED_INSTANT", ""),
    "TOKEN_SECRET": os.environ.get("CLINIC_TOKEN_SECRET", "change-me-in-production-0f6d1c2b9a"),
    "TOKEN_TTL": timedelta(hours=8),
    "BOOKING_WINDOW_DAYS": 60,
    "LATE_CANCEL_HOURS": 24,
    "NO_SHOW_FEE": "40.00",
    "REMINDERS_ENABLED": os.environ.get("CLINIC_REMINDERS_ENABLED", "1") == "1",
    "REMINDER_LEAD_TIME": timedelta(hours=24),
    "REMINDER_INTERVAL": timedelta(minutes=15),
    # Loads the demo data when the database is first migrated.
    "SEED": os.environ.get("CLINIC_SEED", "1") == "1",
}
