from django.conf import settings
from django.db import migrations


def load_demo_data(apps, schema_editor):
    from clinic.seed import demo

    if settings.CLINIC.get("SEED", True):
        demo.load(apps)


class Migration(migrations.Migration):
    dependencies = [("clinic", "0001_initial")]

    operations = [migrations.RunPython(load_demo_data, migrations.RunPython.noop)]
