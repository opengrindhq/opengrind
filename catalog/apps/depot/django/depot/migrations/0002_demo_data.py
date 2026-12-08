from django.conf import settings
from django.db import migrations


def load_demo_data(apps, schema_editor):
    from depot.seed import demo

    if settings.DEPOT.get("SEED", True):
        demo.load(apps)


class Migration(migrations.Migration):
    dependencies = [("depot", "0001_initial")]

    operations = [migrations.RunPython(load_demo_data, migrations.RunPython.noop)]
