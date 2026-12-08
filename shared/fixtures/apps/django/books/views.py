import json

from django.http import JsonResponse
from django.views.decorators.csrf import csrf_exempt

from .models import Book


@csrf_exempt
def books(request):
    if request.method == "POST":
        body = json.loads(request.body or b"{}")
        title = str(body.get("title") or "").strip()
        if not title:
            return JsonResponse({"error": "title is required"}, status=400)
        book = Book.objects.create(title=title, year=body.get("year"))
        return JsonResponse(book.as_json(), status=201)
    return JsonResponse([b.as_json() for b in Book.objects.order_by("id")], safe=False)


def book(request, book_id):
    found = Book.objects.filter(id=book_id).first()
    if found is None:
        return JsonResponse({"error": "not found"}, status=404)
    return JsonResponse(found.as_json())
