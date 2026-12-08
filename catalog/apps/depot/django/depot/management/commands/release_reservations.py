import logging
import time

from django.core.management.base import BaseCommand

from depot.config import depot_settings
from depot.services.release import release_expired

log = logging.getLogger(__name__)


class Command(BaseCommand):
    help = "Expires unpaid orders whose hold ran out, once or (with --loop) every DEPOT['RELEASE_INTERVAL']."

    def add_arguments(self, parser):
        parser.add_argument("--loop", action="store_true", help="keep running, one round per interval")

    def handle(self, *args, loop=False, **options):
        settings = depot_settings()
        if not settings.release_enabled:
            self.stdout.write("the release job is off (DEPOT['RELEASE_ENABLED'])")
            return
        while True:
            released = release_expired()
            if not loop:
                self.stdout.write(f"released {released} orders")
                return
            time.sleep(settings.release_interval.total_seconds())
