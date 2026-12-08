from fields import CounterField, ListField, TextField


class FieldKinds:
    """Makes an empty field from its kind's name. The one place that knows the names."""

    @staticmethod
    def make(kind):
        makers = {"text": TextField, "counter": CounterField, "list": ListField}
        return makers[kind]() if kind in makers else None
