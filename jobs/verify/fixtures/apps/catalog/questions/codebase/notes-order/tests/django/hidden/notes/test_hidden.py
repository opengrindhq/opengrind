import json

from django.test import SimpleTestCase

from notes import service as service_module


class NotesHiddenTests(SimpleTestCase):
    def setUp(self):
        service_module.service.__init__()

    def post(self, path, body=None):
        return self.client.post(path, json.dumps(body or {}), content_type="application/json")

    def test_rejects_a_blank_title(self):
        self.assertEqual(self.post("/api/notes", {"title": "   "}).status_code, 400)

    def test_keeps_the_title_trimmed(self):
        self.assertEqual(self.post("/api/notes", {"title": "  Plan "}).json()["title"], "Plan")

    def test_archiving_an_unknown_note_is_not_found(self):
        self.assertEqual(self.post("/api/notes/99/archive").status_code, 404)
