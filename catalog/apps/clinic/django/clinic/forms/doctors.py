from django import forms

from clinic.forms.fields import ClockTimeField, ListField
from clinic.models import DayOfWeek


class HoursBlockForm(forms.Form):
    dayOfWeek = forms.TypedChoiceField(choices=[(d.name, d.name) for d in DayOfWeek], coerce=lambda name: DayOfWeek[name],
                                       error_messages={"required": "must not be null",
                                                       "invalid_choice": "cannot read this value"})
    start = ClockTimeField()
    end = ClockTimeField()


class WorkingHoursForm(forms.Form):
    """Replaces the doctor's whole weekly timetable."""

    blocks = ListField(max_items=21, item_form=HoursBlockForm)
