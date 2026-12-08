from django.db import models


class Book(models.Model):
    title = models.CharField(max_length=200)
    year = models.IntegerField(null=True)

    def as_json(self):
        return {"id": self.id, "title": self.title, "year": self.year}
