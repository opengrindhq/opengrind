from django.test import TestCase

from books.models import Book


class BookTests(TestCase):
    def setUp(self):
        Book.objects.create(title="The Quiet Harbour", year=2011)
        Book.objects.create(title="Notes on Rivers", year=1998)

    def test_lists_the_seeded_books(self):
        response = self.client.get("/books")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(len(response.json()), 2)

    def test_missing_book_is_404(self):
        self.assertEqual(self.client.get("/books/99").status_code, 404)

    def test_adds_a_book(self):
        response = self.client.post("/books", {"title": "Small Hours", "year": 2020}, content_type="application/json")
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["title"], "Small Hours")

    # Fails on purpose: the runner's tests check that a failure is reported with its message, file and line.
    def test_rejects_a_book_with_no_title(self):
        response = self.client.post("/books", {"year": 2020}, content_type="application/json")
        self.assertEqual(response.status_code, 422)
