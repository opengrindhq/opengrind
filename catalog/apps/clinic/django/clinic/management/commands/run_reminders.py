import logging
import time

from django.core.management.base import BaseCommand

from clinic.config import clinic_settings
from clinic.scheduler.reminders import send_due_reminders

log = logging.getLogger(__name__)


class Command(BaseCommand):
    help = "Sends the due appointment reminders, once or (with --loop) every CLINIC['REMINDER_INTERVAL']."

    def add_arguments(self, parser):
        parser.add_argument("--loop", action="store_true", help="keep running, one round per interval")

    def handle(self, *args, loop=False, **options):
        settings = clinic_settings()
        if not settings.reminders_enabled:
            self.stdout.write("reminders are off (CLINIC['REMINDERS_ENABLED'])")
            return
        while True:
            sent = send_due_reminders()
            if sent:
                log.info("sent %d appointment reminders", sent)
            if not loop:
                self.stdout.write(f"sent {sent} reminders")
                return
            time.sleep(settings.reminder_interval.total_seconds())
