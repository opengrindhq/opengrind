import json

from django.test import SimpleTestCase

from notes import service as service_module


class NotesTaskTests(SimpleTestCase):
    def setUp(self):
        service_module.service.__init__()

    def post(self, path, body=None):
        return self.client.post(path, json.dumps(body or {}), content_type="application/json")

    def test_creates_a_note(self):
        response = self.post("/api/notes", {"title": "Plan"})
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["title"], "Plan")

    def test_lists_notes_newest_first(self):
        self.post("/api/notes", {"title": "first"})
        self.post("/api/notes", {"title": "second"})
        self.assertEqual(self.client.get("/api/notes").json()[0]["title"], "second")

    def test_rejects_an_empty_title(self):
        self.assertEqual(self.post("/api/notes", {"title": ""}).status_code, 400)

    def test_archives_a_note(self):
        self.post("/api/notes", {"title": "old"})
        response = self.post("/api/notes/1/archive")
        self.assertEqual(response.status_code, 200)
        self.assertTrue(response.json()["archived"])
