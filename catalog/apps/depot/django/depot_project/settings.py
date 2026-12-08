"""Settings for the depot service.

The depot's own settings are in DEPOT at the end. Most of them can be set from the environment, so a deployment
needs no edit here.
"""
import os
import sys
from datetime import timedelta
from pathlib import Path

BASE_DIR = Path(__file__).resolve().parent.parent

SECRET_KEY = os.environ.get("DJANGO_SECRET_KEY", "dev-only-8d2f6a1c4e9b7035")
DEBUG = os.environ.get("DJANGO_DEBUG", "") == "1"
ALLOWED_HOSTS = os.environ.get("DJANGO_ALLOWED_HOSTS", "localhost,127.0.0.1,[::1]").split(",")

INSTALLED_APPS = [
    "depot",
]

# No sessions, no CSRF and no admin site: callers sign in with a bearer token on every request (see depot.security).
MIDDLEWARE = [
    "django.middleware.security.SecurityMiddleware",
    "depot.errors.ApiErrorMiddleware",
    "depot.security.middleware.TokenAuthenticationMiddleware",
    "depot.security.middleware.AccessRulesMiddleware",
]

ROOT_URLCONF = "depot_project.urls"
APPEND_SLASH = False

DATABASES = {
    "default": {
        "ENGINE": "django.db.backends.sqlite3",
        "NAME": os.environ.get("DEPOT_DB", str(BASE_DIR / "depot.sqlite3")),
    }
}
DEFAULT_AUTO_FIELD = "django.db.models.BigAutoField"

# The depot works in UTC throughout, so the database holds plain datetimes that are all UTC.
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
    "root": {"handlers": ["console"], "level": os.environ.get("DEPOT_LOG_LEVEL", "INFO")},
    # A 4xx is an answer, not a problem worth a log line.
    "loggers": {"django.request": {"level": "ERROR"}},
}

DEPOT = {
    # Empty means the real clock. Set it to an instant such as 2027-03-15T09:00:00Z to freeze time.
    "CLOCK_FIXED_INSTANT": os.environ.get("DEPOT_CLOCK_FIXED_INSTANT", ""),
    "TOKEN_SECRET": os.environ.get("DEPOT_TOKEN_SECRET", "change-me-before-going-live-7c41d9e0b2"),
    "TOKEN_TTL": timedelta(hours=8),
    # How long a checkout holds its stock before an unpaid order expires.
    "RESERVATION_HOLD": timedelta(minutes=30),
    "RELEASE_ENABLED": os.environ.get("DEPOT_RELEASE_ENABLED", "1") == "1",
    "RELEASE_INTERVAL": timedelta(minutes=1),
    "SHIPPING_FEE_CENTS": 495,
    "SHIPPING_FREE_FROM_CENTS": 5000,
    "RETURN_WINDOW_DAYS": 30,
    # Loads the demo data when the database is first migrated.
    "SEED": os.environ.get("DEPOT_SEED", "1") == "1",
}
